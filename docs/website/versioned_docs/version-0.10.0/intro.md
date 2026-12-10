---
sidebar_position: 1
title: Welcome to QAROS
description: What QAROS is, who this documentation is for, and where to start.
---

# Welcome to QAROS

QAROS is Quaternar's AR/VR middleware: it lets you add multi-device, multi-user AR/VR capabilities to an existing 3D application without rebuilding it. Your application keeps rendering the way it always has; QAROS streams its output to headsets, tablets, and phones, composites content from several applications into one coherent shared space, and handles discovery, security, input, and session management for you.

**Don't rewrite. Extend.**

## How this documentation is organized

The documentation is split into three self-contained guides by audience, plus generated API references. Each guide has its own navigation, so you stay in one guide to accomplish your goals.

- **[User Guide](/docs/user-guide/qaros-world)** - for people who join a QAROS Hub from a device, and for anyone wanting a non-technical picture. It explains the QAROS world without code: joining your first Shared Space, connecting to the Hub, onboarding your device, understanding the shared space, and working in it.
- **[Developer Guide](/docs/developer-guide/getting-started)** - for engineers integrating the QAROS API (C, C#/.NET or Rust) into their application: SDK setup, API conventions, coordinate systems, onboarding and sessions, streaming rendered frames, GUI panels, and app volumes. Code samples are selectable per language, and tutorials are backed by example programs compiled as part of this repository, so every referenced snippet is real, valid code.
- **[Administrator & Operator Guide](/docs/operator-guide/overview)** - for people who install, secure, configure, run, and maintain a Hub: system requirements, installation, Hub operation, networking and Hub federation, the security model, device management, the mixer, and maintenance.
- **[C API Reference](/api/qar-streaming-c/)** - the complete API reference, generated from the C headers with Doxygen.
- **[C# API Reference](/api/qar-streaming-sharp/)** - the reference for the `Quaternar.Qaros` namespaces, generated from the binding's XML documentation comments.

A shared **[Glossary](/docs/glossary)** defines the cross-cutting terms.

## The elevator pitch, in one diagram

A **Hub** (a powerful workstation) runs your 3D applications and the QAROS runtime. Devices - HoloLens, Android phones and tablets, VR headsets, desktop viewers - **onboard** to the Hub with a short pairing code and join a shared **Shared Space**. In the developer/runtime model, that Shared Space maps to a **session**. Each application renders into an **app volume** (a 3D region inside the space, potentially spanning multiple rooms); the **mixer** composites all volumes into one personalized, latency-compensated view per user, and **GUI panels** provide shared 2D interfaces floating in 3D space.

![QAROS world overview](../../versioned_assets/qaros-world-overview-a788d7498fc5.png)

## Where to start

| I want to... | Start here |
|---|---|
| Understand what QAROS is made of | [The QAROS World](/docs/user-guide/qaros-world) |
| Join a Shared Space from my device | [User Guide: Getting Started](/docs/user-guide/getting-started) |
| Connect a HoloLens / Android device | [Onboarding Devices](/docs/user-guide/onboarding-devices) |
| Install and run a Hub | [Installation](/docs/operator-guide/installation) |
| Run and manage a Hub | [Operator Guide: Overview](/docs/operator-guide/overview) |
| Do a task in the Visualizer, step by step | [Visualizer Tutorials](/docs/category/visualizer-tutorials) |
| Understand the security model | [Security Model](/docs/operator-guide/security-model) |
| Integrate the API into my app | [Developer Guide: Getting Started](/docs/developer-guide/getting-started) |
| Stream my rendered frames | [Rendering Streams](/docs/developer-guide/rendering-streams) |
| Stream a Unity scene | [Unity](/docs/developer-guide/unity) |
| Use Ogre, Qt or RViz2 with QAROS | [Ogre, Qt and RViz2 on QAROS](/docs/developer-guide/ogre-qt-rviz) |
| Stream an Ogre scene to QAROS | [Streaming an Ogre Scene to QAROS](/docs/developer-guide/ogre-streaming) |
| Run RViz2 with the QAROS plugin | [Running the RViz2 Plugin on Windows](/docs/operator-guide/rviz2-plugin) |
| Browse the full C API | [C API Reference](/api/qar-streaming-c/) |
