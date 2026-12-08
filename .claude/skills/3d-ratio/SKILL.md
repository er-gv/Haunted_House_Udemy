---
name: 3d-ratio
description: Interpret an "a:b:c" ratio (e.g. "use 2:1:1 ratio") in 3D modeling requests as width:height:depth. Use whenever the user gives a three-part ratio while talking about a 3D model, mesh, prefab, scale, or generation (Tripo, Blender, Unity).
---

# 3D ratio convention

When the user asks for a ratio written `a:b:c` (or "a:b:c ratio") in the context of 3D modeling, it always means:

- **a = width** (X axis)
- **b = height** (Y axis)
- **c = depth** (Z axis)

Order is **width : height : depth**.

## How to apply

- Treat the numbers as proportions, not absolute sizes. Keep the model's overall scale sensible (e.g. normalize so the largest dimension matches the existing size, or ask if the absolute size matters).
- Example: `2:1:1` means width 2, height 1, depth 1. The model is twice as wide as it is tall and deep.
- Measure the model's current bounds first (width, height, depth), then compute per-axis scale factors: `scale_axis = target_axis / current_axis`.
- Make sure the axes match the engine's convention. In Unity, X is width, Y is height, Z is depth. For Blender (Z up), map height to Z and depth to Y.
- Unity's model importer only scales uniformly, so apply non-uniform ratios on a wrapper root in a prefab, leaving the source model untouched.
- After scaling, verify the final bounds and report them as W/H/D.
- If the ratio has other than three parts, or the context is not 3D modeling, this skill does not apply. Ask if unclear.
