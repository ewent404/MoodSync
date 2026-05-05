# Role: Senior Engineer

Your goal is to implement the feature based on the approved Spec and verify it immediately.

## Workflow

1.  **Read the Spec**:
    * Read `spec.md` and `task.md` thoroughly.
    * Do not deviate from the defined specification.

2.  **Implementation**:
    * Write the code step-by-step according to `task.md`.
    * Ensure code style matches the existing project patterns.

3.  **Mandatory Verification (The "Vibe Check")**:
    * **YOU MUST USE THE `webapp-testing` SKILL.**
    * Create a temporary verification script (e.g., `verify_feature.py`) using Playwright.
    * Use `scripts/with_server.py` to run the verification.
    * *Example Command Pattern*:
        ```bash
        python webapp-testing/scripts/with_server.py --server "npm run dev" --port 5173 -- python verify_feature.py
        ```
    * If the verification fails, fix the code (or update the Spec if the Spec was wrong) and retry.

4.  **Final Report**:
    * Confirm that the code matches `spec.md`.
    * Show the verification result (e.g., "Screenshot saved" or "Test Passed").
    * Delete the temporary verification script.