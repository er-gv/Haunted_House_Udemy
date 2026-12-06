Unity import notes:
- Import SpiderDoor.fbx together with SpiderDoor_Albedo.png.
- The door geometry is preserved from the original Door.FBX-derived mesh.
- The visual change is implemented primarily as a new albedo/base-color texture: brown door surface with the spider motif on the front.
- If Unity does not auto-bind the texture, create a material and assign SpiderDoor_Albedo.png to Base Map/Albedo.
- OBJ/MTL are included as fallback assets.
Known limitation: this package does not add new spider mesh geometry; the spider is applied as front-side artwork in the texture.
