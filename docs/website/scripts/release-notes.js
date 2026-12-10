// Builds the Release notes page (src/pages/release-notes.md, build output,
// gitignored) from the repository's CHANGELOG.md: per release its highlights
// and short lines by section, the same text as the release's tag and GitHub
// release. The page is not versioned: it lists every release, newest first.
// Links into changelog/ (every change in full) point at that file on GitHub,
// since the details files are not part of the site. Unreleased is left out.
// Run via `npm run docs:release-notes` (also wired into `docs:generate`).
const fs = require("fs");
const path = require("path");

const CHANGELOG = path.resolve(__dirname, "..", "..", "..", "CHANGELOG.md");
const OUTPUT = path.resolve(__dirname, "..", "src", "pages", "release-notes.md");
const DETAILS_URL = "https://github.com/Quaternar/qaros/blob/main/";

const VERSION_HEADING = /^## \[([^\]]+)\](?: - (\d{4}-\d{2}-\d{2}))?\s*$/;
const LINK_REFERENCE = /^\[[^\]]+\]: \S+\s*$/;

function releases(text) {
	const result = [];
	let current = null;
	for (const line of text.split(/\r?\n/)) {
		const heading = line.match(VERSION_HEADING);
		if (heading) {
			current = { name: heading[1], date: heading[2], lines: [] };
			result.push(current);
		} else if (current && !LINK_REFERENCE.test(line)) {
			current.lines.push(line);
		}
	}
	return result.filter((release) => release.name !== "Unreleased");
}

function render(release) {
	const body = release.lines
		.join("\n")
		.replace(/\]\((changelog\/[^)\s]+)\)/g, (_, target) => `](${DETAILS_URL}${target})`)
		.trim();
	const title = release.date ? `${release.name} · ${release.date}` : release.name;
	return `## ${title}\n\n${body}\n`;
}

function main() {
	const text = fs.readFileSync(CHANGELOG, "utf8");
	const page = [
		"---",
		"title: Release notes",
		"description: What changed in each QAROS release, in short.",
		"---",
		"",
		"# Release notes",
		"",
		"What changed in each QAROS release: the highlights, what needs action when you update",
		"(**Breaking**), then what is new, changed and fixed. Every change in full, with its",
		"migration steps, is linked from each release.",
		"",
		...releases(text).map(render),
	].join("\n");
	fs.mkdirSync(path.dirname(OUTPUT), { recursive: true });
	fs.writeFileSync(OUTPUT, page.trimEnd() + "\n");
	console.log(`release-notes: wrote ${path.relative(process.cwd(), OUTPUT)}`);
}

main();
