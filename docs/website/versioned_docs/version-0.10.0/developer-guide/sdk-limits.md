---
sidebar_position: 11.5
title: Limits and Behaviors to Design Around
description: Where the C API offers no call or leaves a question open — retiring a video stream, resizing one, locating the operator, what a query costs — and the gesture rules to know before you build on it.
---

# Limits and Behaviors to Design Around

This page collects points where the C API offers no call or leaves a question open, so that you design around them from the start. The first sections rest on the header `qar_streaming.h` that this guide documents and, where they say so, on the documentation comments of the C# binding; each says what these state and what they do not. The sections from [After a Hub restart](#after-a-hub-restart) on describe behavior of QAROS that the header does not document, met in practice by the [Ogre, Qt and RViz2 libraries](/docs/developer-guide/ogre-qt-rviz), and how to work with it.

## Ending a video stream

A **video sender** (`qar_video_sender_create`) owns a logical video stream with a library-generated stream id, and a stream panel shows that stream. The C header declares no call that stops, retires or withdraws a stream, apart from destroying the sender:

- `qar_video_sender_handle_destroy` destroys the sender handle and returns `void`. There is no status to check, and the C header does not say what a receiver of the stream sees. The C# binding documents `PrimarylessVideoSender.Dispose` as closing the stream to every receiver after the frames that are still being sent have drained.
- `qar_gui_panels_close_panel` closes and removes the panel. The header does not say that the stream behind the panel ends.

Plan for this:

- Treat the panel and the sender as two lifetimes. Do not assume that closing a panel ends the stream behind it; the header describes only the panel. Destroy the sender when you no longer need the stream.
- Do not build on a receiver learning that its stream has ended: destroying the sender returns nothing that you can check, and the header describes no notification. A receiver of a stream whose sender is gone can keep retrying it until its own peer goes away.
- To stop showing a video, close its panel. To show a different video in an existing stream panel, give it the other stream with `qar_gui_panels_set_stream`.

## Changing the size of a video

The resolution of a stream panel comes from the layout of its sender: the header says that the panel receiver is allocated from the layout of the sender that the stream id names, and that `qar_gui_panels_set_stream` takes the resolution from the current layout of the sender it is given. `qar_video_sender_change_layout` has the one-line comment "Retrieve or change the CPU ingress layout" and nothing more. Unlike `qar_render_sender_change_layout`, which is documented as a request for a layout change for subsequent frames, it does not say what happens to a receiver that is already attached. The C# binding documents `PrimarylessVideoSender.ChangeLayout` for the sender's own frame only: the new frame resources are created on the calling thread, the previous layout stays usable if that fails, and texture handles cached from an earlier frame do not survive a successful change.

Plan for this:

- Fix the layout of a video sender before you create the panel for it, and treat it as fixed.
- When the size must change, create a new sender with the new layout and give the panel the new stream with `qar_gui_panels_set_stream`, or create a new panel for it. The header says that the layout of the new sender determines the receiver resolution; it does not describe how the swap looks to a viewer.
- `qar_gui_panels_change_size` changes the size of the panel in meters and its content scale. The header takes the receiver resolution from the sender, not from the panel size.

## Where the operator is

No call asks where the operator stands or looks. The header returns the pose of a viewer only with a render sender:

- `qar_render_frame_info_get_view_pose` gives the pose of a view, and for a view of eye `QAR_VIDEO_FRAME_VIEW_EYE_NONE` the head pose, in the app content space of the app volume that the sender is bound to.
- `qar_render_sender_last_hands` returns the newest hand sample of the same sender, also in app content space. Both hands are untracked unless the target peer is focused on the volume and not editing it, and the volume resolves.

The other pose getters of the header return the pose of a GUI panel or of an app volume, and a peer spec carries no pose. An application that only shows GUI panels has no render sender, so it cannot know where the operator is. Place its panels at positions that do not depend on the operator, or take the viewer pose from a render sender that the application already runs.

## What a stream panel ignores or refuses

A GUI panel shows a page at a URI, a page your session serves or a video stream, chosen at creation with `QarGuiPanelUrlExt`, `QarGuiPanelServedContentExt` or `QarGuiPanelStreamIdExt` (see [Custom GUI Panels](/docs/developer-guide/gui-panels)). A stream panel differs from a web panel in three ways:

- **It ignores the content scale.** For a web panel, `QarGuiPanelSize::content_scale` is the zoom of the page. A stream panel always draws its video at the full panel width, and the renderer scrolls the video vertically when it is taller than the panel.
- **It refuses navigation.** `qar_gui_panels_navigate_to_uri` on a stream panel returns `QAR_STATUS_GUI_PANEL_CHANGE_NOT_PERMITTED`, because the content type of a panel is fixed at creation. A web panel returns the same status from `qar_gui_panels_set_stream`.
- **It reports positions in video pixels.** A position that a gesture reports on a panel (`QarGuiPanelPoint`) is in panel content space. For a stream panel that is the pixel raster of the decoded video image: the origin is the top-left corner as the viewer sees it, +X runs right and +Y runs down.

## How long a query takes

The header documents no duration for a call. A query of the session (`qar_query_app_volumes`, `qar_query_gui_panels` and their counts) and a call that creates or changes a panel or an app volume (`qar_gui_panels_get_or_create`, `qar_gui_panels_set_stream`, `qar_app_volumes_get_or_create`) is a round trip to the Hub. It returns when the Hub has answered, and it waits for as long as the Hub does not answer: while the Hub restarts or cannot be reached, one call can take seconds. A count and the fetch that follows it are two round trips.

Plan for this:

- Do not make a query, a panel call or an app-volume call on a thread that draws a frame or handles input. Queue it for a thread of your own that may wait, and give the other threads the result as a value they read.
- Subscribe instead of polling. `qar_app_volumes_subscribe_updates` reports a change, and `qar_app_volume_get_latest_pose`, `qar_app_volume_get_latest_size`, `qar_app_volume_get_latest_app_pose` and `qar_app_volume_get_latest_app_scale` read the newest known value of a volume. The `qar_qar_adapter` library keeps the placement of its volume this way.
- Count the calls of one operation. A panel that is created or found again (see below) costs several of them, each of which can wait.

## A panel or volume that already exists

`qar_gui_panels_get_or_create` and `qar_app_volumes_get_or_create` derive the identity of the object from a required, stable ASCII common name, so the same name finds the same object in the next session. When the object already exists and is not closed, the call ignores the init (the pose, the size and the content that you pass) and this session takes the object over: set the stream, the size, the pose and the state yourself afterwards. The one exception is a served panel: a `QarGuiPanelServedContentExt` naming a bundle this session published is applied, so the panel shows that page. Call it again for every common name on a new session id. The header does not say whether a panel that was closed can be reopened under its name; for `qar_gui_panels_set_stream` it says that the current layout of the sender sets the resolution of the panel's receiver.

A hidden panel that comes back from `get_or_create` accepts a new stream, a new size and the state `QAR_GUI_PANEL_STATE_VISIBLE`. Right after you show such a panel, the Hub can still report its old stored state (`QAR_GUI_PANEL_STATE_HIDDEN`) once, so check the state you get back and ask again. The libraries that make panels keep the state they asked for during a short time after they asked and check again when it ends; the `qaros` backend of the Qt package holds it for one second. Read back what an existing object holds before you rely on it.

## Gesture rules of an app volume

A peer's gestures against an app volume are mapped by the `QarAppVolumeGestureConfiguration` of the volume. The kinds are `QAR_GESTURE_CLICK`, `QAR_GESTURE_HOVER`, `QAR_GESTURE_SINGLE_POINTER_6DOF`, `QAR_GESTURE_DUAL_POINTER_TRANSLATE_DISTANCE` and `QAR_GESTURE_DUAL_POINTER_ROTATE`. [App Volumes and Gestures](/docs/developer-guide/app-volumes#gestures) shows how to configure and consume them; these are the rules to know on top of that.

- **The order of the list is the priority.** `mapping_rules` is in descending priority: element 0 has the highest. When several gestures are active for the same volume and the same source peer, the runtime applies only the active rule of the highest priority and ignores the rules of lower priority until that gesture ends, is canceled or becomes inactive. A configuration holds at most 16 rules (`QAR_MAX_APP_VOLUME_GESTURE_MAPPING_RULES`).
- **One peer manipulates at a time.** Whatever the allowed peers, the first peer whose manipulation binds holds the volume until that manipulation ends. The manipulations of other peers are refused meanwhile, while their hover and click still arrive. `qar_app_volume_get_gesture_holder` tells you which peer holds the volume.
- **You can restrict who may manipulate.** Chain `QarAppVolumeGestureAllowedPeersExt` from the configuration. Without it, or with an empty list, every peer's gestures may move and scale the app. A gesture from a peer that is not in the list still reaches your application, unmapped. A configuration is replaced whole, so chain the extension every time you change the configuration.
- **A rule that could never work is refused.** `QAR_STATUS_APP_VOLUME_GESTURE_CONFIGURATION_INVALID` comes back for an enabled rule for `QAR_GESTURE_DUAL_POINTER_ROTATE` that moves the app while `rotation_axes` is `QAR_APP_VOLUME_AXIS_NONE`: it would take two-hand gestures over and turn nothing. The volume keeps its previous configuration, and adding a volume with such a configuration fails the same way. Removing the default gesture mode returns the same status.
- **Modes switch whole rule sets.** A gesture mode is one set of mapping rules. `QAR_APP_VOLUME_GESTURE_MODE_DEFAULT` always exists, cannot be removed, and every peer is in it until it is switched with `qar_app_volumes_select_gesture_mode`. A gesture that is already running keeps the mode it began in.

### The default configuration

The header says that `qar_app_volume_gesture_configuration_default` mirrors the configuration that a volume created without a gesture configuration gets, so `gesture_configuration = NULL` gives you these four rules, in this order of priority:

| Priority | Gesture kind | Mapping | Ray |
|---|---|---|---|
| 1 | `QAR_GESTURE_DUAL_POINTER_TRANSLATE_DISTANCE` | the scale of the app, sensitivity based on the app scale, no rotation axes | green |
| 2 | `QAR_GESTURE_SINGLE_POINTER_6DOF` | the pose of the app, no rotation axes | green |
| 3 | `QAR_GESTURE_HOVER` | none | dotted, white |
| 4 | `QAR_GESTURE_CLICK` | none | solid, light green |

Two hands change the scale of the app, one hand moves it, and hover and click are only reported, each with its own ray.

## The C++ SDK headers

The Qt package [`qar_qt_streaming`](/docs/developer-guide/qt-ar-panels) builds its QAROS backend on the header-only C++ SDK `qar-streaming-cpp`, a wrapper over the C header. These are the points of that wrapper that a build depends on:

- **It includes the C header by name.** Its headers include `<qar_streaming.h>`, so a build must have a folder with that header on the include path of every file that includes the wrapper. The macro `QAR_STREAMING_CPP_C_HEADER` names another header to include instead. The wrapper works with a static link and with `QAR_ENABLE_DYNAMIC_LOADING` alike, because it only calls the `qar_*` functions of the header.
- **It needs C++17 or newer.** A build with an older standard stops with an `#error`.
- **MSVC needs no conforming mode.** The wrapper uses no alternative tokens (`not`, `and`, `or`), so MSVC compiles it in C++17 and C++20 with or without `/permissive-`.
- **It needs no C language.** The target `qar-streaming-c-headers` sets no C standard, so a C++-only project (`LANGUAGES CXX`) links the wrapper. It adds `QAR_ENABLE_DYNAMIC_LOADING` to every target that links it. Adding `qar-streaming-c` with `add_subdirectory` builds no examples unless `QAROS_BUILD_EXAMPLES` is on.
- **It pairs with the C header of the same release.** Build the wrapper with the C header of the same QAROS release; the Ogre, Qt and RViz2 libraries take both from their git submodule `external/qaros`. The headers carry no version macro. The 0.10 header lists functions that the dynamic loader requires, and a runtime without one of them fails the load of the module, so a program built on it needs QAROS 0.10.0 or newer ([Compatibility](/docs/developer-guide/compatibility)).
- **It joins as a local app.** `OnboardBuilder::WithLocalApp()` chains `QarOnboardLocalAppExt`, and `WithAppTag` the app tag; `WithInvite` joins a companion. The wrapper has no rejoin or forget, because the C API marks `qar_runtime_rejoin` and `qar_runtime_forget` deprecated. The example of the Qt package joins with it.
- **The C++ headers come from the submodule.** The Qt package builds on the folder `qar-streaming-cpp` of its submodule `external/qaros` and carries no copy of it.

## After a Hub restart

After a restart of the Hub, a render sender that was made for the old Hub may not be asked for frames again. The runtime can restore the 3D transfer without sending a render request for it (the log status `RenderingProducerMissingRenderRequest`), and a receiver can keep asking for the stream id of the old sender for minutes before it switches to a new one. The header describes no call that steers which stream id a receiver asks for.

Plan for this:

- Do not count on a sender that was made for the old Hub being asked for frames again. Release the 3D sender when the Hub process ends and make a new one when the new Hub runs; a restart of the Visualizer alone needs neither. The RViz2 plugin does this ([Ogre, Qt and RViz2 on QAROS](/docs/developer-guide/ogre-qt-rviz#the-3d-sender-across-a-restart-of-the-hub)).
- Keep a last resort for what the Hub process does not show: close and make again a sender whose frame requests keep failing and that has begun no frame for a long time (45 seconds in the plugin).

## A GPU fault while the sender of a visible panel changes

On an NVIDIA adapter, detaching the video sender of a **visible** GUI panel and attaching one of a new size (the `swap` mode of [Resizing](/docs/developer-guide/qt-ar-panels#resizing)) can provoke a fault of the GPU driver and a lost device. A thread that waits for the GPU meanwhile, such as a `glFinish` on the Qt thread, stalls for the length of the fault, about 20 seconds. Moving the wait to a worker that waits for a fence does not remove all of it: a fault that begins inside the host's own buffer swap still holds the host for seconds. GL contexts of one process do not overtake each other on this driver, so only running the QAROS calls in another process would avoid that.

Plan for this: do not swap the sender of a visible panel; make a second panel for the new size, hide the old one and show it again on a return to that size, and never wait for the GPU on a thread that other GL contexts depend on.

## The Visualizer closes an orphaned stream panel

The Visualizer closes a stream GUI panel by itself 300 seconds after the sender behind the panel is gone, unless a publisher attaches to the panel again within that time; its log then says `incoming video destination ... will be closed`. A panel that a session leaves hidden in the Hub loses its video sender when the session ends, and so becomes such an orphan. A Visualizer that starts also closes leftover panels without a publisher, after its receiver has retried them (status 507 `BackendExhaustedRetriesToCreateStream`). This close can crash the Visualizer, and so can `qar_gui_panels_navigate_to_uri` on a visible web panel whose page is stale; QAROS then starts the Visualizer again after several seconds. The header documents neither the 300 seconds nor a way to avoid the close.

Plan for this: attach every panel you leave behind again within 300 seconds, or accept that the Visualizer closes it; hide a web panel before you navigate it; and expect a Visualizer that disappears and comes back after several seconds when it does.

## A quick series of pose updates

When you move a panel with several `qar_gui_panels_update_pose` calls in quick succession, for example five calls 50 ms apart, the position that the runtime holds afterwards can be that of one of the **early** calls, not the target, and the later calls of the series do not move it. A single update lands at its target. After any placement, the position that the runtime holds can drift by a few centimetres, because the compositor of the Visualizer publishes pose updates of its own for the panel. Read the held position with `qar_gui_panel_get_pose` through the panel-update subscription. The header does not say whether updates of a panel are queued, coalesced or overwritten.

Plan for this: send a move of a panel as one update, and take the position that the runtime reports, not the position that you sent, when a later move must start from where the panel really is. Do not take a pose that you read back as the home of a panel without allowing a few centimetres of drift.

## A minimized panel is reported

When a person minimizes a panel in the Visualizer, the app that owns the panel gets the new state through the panel-update subscription (`qar_gui_panels_subscribe_panel_updates`, then `qar_gui_panel_get_state`): `QAR_GUI_PANEL_STATE_MINIMIZED`, and `QAR_GUI_PANEL_STATE_VISIBLE` again when the panel is restored, with no polling and no call that waits. The header names `QAR_GUI_PANEL_STATE_MINIMIZED` but does not say that a minimize is published. Two cautions:

- The first report for a panel that was just shown can be a stale `QAR_GUI_PANEL_STATE_HIDDEN` that `QAR_GUI_PANEL_STATE_VISIBLE` replaces a few milliseconds later. Count a hidden state only once it has held for a while; the RViz2 plugin waits 3 seconds.
- A person cannot close a panel from AR, so a `QAR_GUI_PANEL_STATE_CLOSED` report is rare.

## The viewport of a URL panel

The viewport that the page of a URL panel reports follows the size of its panel. A program that sizes a panel from the reported viewport therefore feeds its own size back into itself, and the panel shrinks or grows step by step. Size a URL panel from a fixed design viewport instead: the Ogre, Qt and RViz2 libraries use 500 by 500 CSS pixels, allow three resizes of one panel in 10 seconds and refuse a width below a floor. The header documents the page zoom (`content_scale`) but no way to configure a viewport: `QarGuiPanelUrlExt` carries only the URL.

## Related pages

- [Custom GUI Panels](/docs/developer-guide/gui-panels) — creating, changing and observing panels.
- [Rendering Streams](/docs/developer-guide/rendering-streams) — the render sender, its frame loop and layouts.
- [App Volumes and Gestures](/docs/developer-guide/app-volumes#gestures) — configuring and consuming gestures.
- [Troubleshooting](/docs/developer-guide/troubleshooting) — status codes and frequent integration mistakes.
- [Video in GUI Panels, and Qt Widgets as AR Panels](/docs/developer-guide/qt-ar-panels) — showing a video in a panel, and the Qt package built on it.
- [Ogre, Qt and RViz2 on QAROS](/docs/developer-guide/ogre-qt-rviz) — the libraries that work around the behavior this page describes.
