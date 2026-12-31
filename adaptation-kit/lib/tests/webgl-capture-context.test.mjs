// Tests of webgl-capture-context@1: which WebGL context becomes the application's, and that only
// that context's viewport is confined to the page region.
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import test from "node:test";
import vm from "node:vm";

const source = readFileSync(new URL("../webgl-capture-context@1.js", import.meta.url), "utf8")
	.replaceAll("__PAGE_REGION_WIDTH__", "640")
	.replaceAll("__PAGE_REGION_HEIGHT__", "480");

// A page with a fake canvas element: `getContext` returns one recording context per canvas and type,
// as a browser does. `existing` canvases are in the document before the script runs.
function page({ existing = [] } = {}) {
	class HTMLCanvasElement {
		constructor({ connected = true } = {}) {
			this.isConnected = connected;
			this.width = 1024;
			this.height = 1024;
			this.contexts = new Map();
		}
	}
	HTMLCanvasElement.prototype.getContext = function (type) {
		if (type !== "webgl" && type !== "webgl2" && type !== "2d") return null;
		if (!this.contexts.has(type)) {
			const calls = [];
			const gl = {
				type, canvas: this, calls, SCISSOR_TEST: 3089,
				viewport: (...args) => calls.push(["viewport", ...args]),
				scissor: (...args) => calls.push(["scissor", ...args]),
				enable: (...args) => calls.push(["enable", ...args]),
			};
			if (type === "webgl2") gl.texStorage2D = () => {};
			this.contexts.set(type, gl);
		}
		return this.contexts.get(type);
	};
	const canvases = existing.map((options) => new HTMLCanvasElement(options));
	const window = {};
	const context = { window, HTMLCanvasElement, WeakRef, console, document: { querySelectorAll: () => canvases } };
	const run = () => vm.runInNewContext(source, context);
	run();
	const createCanvas = (options) => new HTMLCanvasElement(options);
	return { window, state: window.__qarAdaptationState, createCanvas, canvases, run };
}

test("a context created after the application's one does not replace it", () => {
	const { state, createCanvas } = page();
	const appCanvas = createCanvas();
	const appGl = appCanvas.getContext("webgl2");
	assert.equal(state.gl, appGl);
	assert.equal(state.canvas, appCanvas);

	// A DevTools probe or a library's feature detection, on a canvas never attached.
	const probe = createCanvas({ connected: false }).getContext("webgl");
	// A helper canvas the page attaches later.
	const helper = createCanvas().getContext("webgl2");

	assert.equal(state.gl, appGl, "the stray contexts must not become the application's");
	assert.equal(state.canvas, appCanvas);
	assert.equal(typeof state.gl.texStorage2D, "function", "still the WebGL2 context");
	assert.equal(typeof state.originalViewport, "function");

	appGl.viewport(0, 0, 1024, 1024);
	assert.deepEqual(appGl.calls, [["enable", 3089], ["viewport", 0, 544, 640, 480], ["scissor", 0, 544, 640, 480]]);
	probe.viewport(0, 0, 8, 8);
	helper.viewport(0, 0, 16, 16);
	assert.deepEqual(probe.calls, [["viewport", 0, 0, 8, 8]], "a stray context keeps its own viewport");
	assert.deepEqual(helper.calls, [["viewport", 0, 0, 16, 16]]);
});

test("an early probe on a detached canvas gives way to the application's attached canvas", () => {
	const { state, createCanvas } = page();
	const probe = createCanvas({ connected: false }).getContext("webgl");
	assert.equal(state.gl, probe, "the only context so far");

	// The application creates its canvas detached, gets its context, then attaches the canvas.
	const appCanvas = createCanvas({ connected: false });
	const appGl = appCanvas.getContext("webgl2");
	assert.equal(state.gl, probe, "neither canvas is shown yet: the earliest stays");
	appCanvas.isConnected = true;
	assert.equal(state.gl, appGl);
	assert.equal(state.canvas, appCanvas);
});

test("a context the adaptation pins wins over the automatic choice", () => {
	const { state, createCanvas } = page();
	const first = createCanvas().getContext("webgl2");
	const named = createCanvas();
	const namedGl = named.getContext("webgl2");
	assert.equal(state.gl, first);
	state.canvas = named;
	assert.equal(state.gl, namedGl);
	createCanvas().getContext("webgl2");
	assert.equal(state.gl, namedGl);
	state.gl = first;
	assert.equal(state.canvas, first.canvas);
});

test("a context acquired before the script ran is adopted, and a second run keeps it", () => {
	const app = page({ existing: [{}] });
	const appGl = app.canvases[0].getContext("webgl2");
	assert.equal(app.state.gl, appGl);
	app.run();
	app.createCanvas({ connected: false }).getContext("webgl");
	assert.equal(app.window.__qarAdaptationState.gl, appGl);
});

test("a render-frame request reaches the real viewport while confinement is suspended", () => {
	const { state, createCanvas } = page();
	const appGl = createCanvas().getContext("webgl2");
	state.suspendConfinement = true;
	appGl.viewport(64, 0, 64, 32);
	assert.deepEqual(appGl.calls, [["viewport", 64, 0, 64, 32]]);
});
