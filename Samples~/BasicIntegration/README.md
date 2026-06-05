# Basic Integration sample

1. Create a new scene (or open any existing one).
2. Add an empty GameObject named `YesDemo`.
3. Attach the `YesSDKDemo` script to it.
4. Press Play. Buttons exercise every YES SDK API; results stream into the on-screen log.

In the Editor the demo runs against the mock provider. To smoke-test the real bridge, build the
scene to WebGL and load it inside the YES app (or a parent iframe).
