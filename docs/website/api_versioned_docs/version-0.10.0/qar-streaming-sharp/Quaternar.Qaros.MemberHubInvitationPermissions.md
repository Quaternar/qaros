---
title: "MemberHubInvitationPermissions enum"
sidebar_label: "MemberHubInvitationPermissions"
description: "What a member-hub invitation lets the joining hub do at the primary."
---

# MemberHubInvitationPermissions enum

What a member-hub invitation lets the joining hub do at the primary.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [MemberHubInvitation.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/MemberHubInvitation.cs#L101)

```csharp
[Flags]
public enum MemberHubInvitationPermissions : uint
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | The primary's defaults: [`MemberHubInvitationPermissions.Join`](#join), [`MemberHubInvitationPermissions.Rejoin`](#rejoin) and [`MemberHubInvitationPermissions.BringDevices`](#bringdevices). |
| <a id="join"></a>`Join` | `1` | A hub the primary does not know joins as a new member. |
| <a id="rejoin"></a>`Rejoin` | `2` | A member the primary admitted before (and has not removed) is answered again. |
| <a id="readmit"></a>`Readmit` | `4` | A member the primary's operator removed is admitted again. |
| <a id="bringdevices"></a>`BringDevices` | `8` | A hub that was a primary of its own moves its devices, launcher children and approved apps along. |
