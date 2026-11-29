import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import { fileURLToPath } from "node:url";

export default defineConfig({
  plugins: [react()],
  resolve: {
    alias: {
      "@games": fileURLToPath(new URL("../games", import.meta.url)),
    },
  },
  server: {
    host: true,
    port: 5173,
    strictPort: true,
    proxy: {
      "/api": "http://localhost:5000",
      "/hub": { target: "http://localhost:5000", ws: true },
    },
  },
  build: {
    outDir: "../server/AndyBox.Host/wwwroot",
    emptyOutDir: true,
  },
});
