# NPC dialogue — first slice

Not executed yet. Build with dotnet build game/ManiacMansionReimagined.csproj.

- Given a hidden fact or insufficient hint level, when candidates are filtered, then the associated reply is absent.
- Given an unauthorized action, when candidates are filtered, then the associated reply is absent.
- Given a model returning an unknown ID or arbitrary prose, then the approved fallback is returned.
- Given an unavailable model or timeout, then the fallback is returned; external cancellation propagates.
- Given two player characters speaking to Ed, then their histories remain isolated.
- Given a snapshot restored into a new memory instance, then accepted turns survive.
- Given a stale revision, the future game-thread caller must discard the result before displaying or executing it (not wired yet).
- FR/EN: candidate IDs match; model cannot introduce arbitrary text.

The first slice selects authored replies rather than displaying generated prose. This deliberately prevents hallucinated clues. Free-form generation, actual action execution, save-slot serialization, UI and live NPC integration remain to be implemented. Use an HTTP client with redirects disabled when wiring the adapter. Supply the localized system prompt from the Ed profile and configure the local model identifier and endpoint.
