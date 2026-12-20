// Compatibility entry point for the original Bernard command.
process.argv[2] = "bernard";
await import("../sprite/build.mjs");
