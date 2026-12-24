# Pattern README template

Use the registered display name as the title. Build one lesson around the actual runner, the types it uses, the calls it makes, and the results a learner can see.

Use the [engineering guidelines](engineering-guidelines.md) for the runnable example and its implementation excerpts. Check exact path casing, consumed results, diagram participants, and the recorded output when the example changes.

Each lesson covers the topics in this outline. Combine closely related material when it reads more clearly in one section. The direct approach and its limitations can share **Without the Pattern**. The participant roles and folder layout can be included in **File-by-File Explanation**. The advantages and disadvantages can share one heading. Keep **Difficulty** and **Expected Output** in their exact forms because the console and tests consume them.

| Heading | What to include |
|---|---|
| Pattern Overview | Introduce the example and link its category. |
| Difficulty | Use 🟢 Beginner, 🟡 Intermediate, or 🔴 Advanced consistently with the index and learning path. Explain the skill involved. |
| Prerequisites | Name the C# ideas a learner needs and link to the relevant section of the learning guide. |
| Intent | Explain the design goal in one sentence. |
| The Problem | Describe the pressure that makes the direct approach awkward. |
| Real-World Analogy | Explain a familiar situation with the same design trade-off. |
| Without the Pattern | Show a direct C# approach and the simple case where it is adequate. |
| Why the Previous Solution Becomes a Problem | Name the change that makes the direct approach harder to maintain. |
| With the Pattern | Explain the actual implementation, show a short C# excerpt, and link to the runner. |
| UML Class Diagram | Use a Mermaid class diagram with the actual participants and significant relationships. |
| Pattern Participants | Introduce the main roles and where their responsibilities meet. |
| Folder Structure | Explain where the roles and runnable example live. |
| File-by-File Explanation | Link every source file in a table of roles, responsibilities, and reasons. Suggest a reading order. |
| Step-by-Step Execution | Give the runnable CLI command and follow the actual calls in numbered steps. Add a sequence or state diagram when it clarifies the flow. |
| Expected Output | Put the observed console output in a `text` fence immediately after this heading and a blank line. The application tests read that exact section. |
| Unit Tests Explained | Link to the fixture and explain the behavior proven by its tests. |
| When to Use | Give a condition that justifies the pattern. |
| When Not to Use | Describe a simpler approach for a smaller problem. |
| Advantages | Explain the concrete benefit. |
| Disadvantages | Explain the implementation cost or limitation. |
| Real-World Use Cases | Give one or two applied examples. |
| Common Beginner Mistakes | Name a specific misuse and its consequence. |
| Practical Exercise | Give a small task that uses the example and asks the learner to predict an observable result. |
| Related Patterns | Link to related guides and explain the difference or connection. |
| Summary | End with a point the reader can apply to a new problem. |
| Navigation | Link home, the index, category, learning path, and related patterns. Follow the learning path for previous and next lessons. |

[Repository home](../README.md) · [Learning guide](LEARNING_GUIDE.md) · [Documentation](README.md)
