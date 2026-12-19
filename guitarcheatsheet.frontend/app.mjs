import { open } from "./browser/GuitarCheatSheet.Frontend.mjs";

const app = await open();
app.start();
addEventListener("pagehide", () => app.close());
