# RepoValidator

## Overview
RepoValidator is a .NET 8 ASP.NET Core Razor Pages web application designed to validate GitHub repositories against a set of predefined rules. It checks for the presence of essential files and structures, such as README sections, prompt logs, minimum pages, and multiple layouts, providing a pass/fail assessment with detailed results.

## Prompt History
See [.copilot/prompts/prompt-log.md](.copilot/prompts/prompt-log.md) for the full prompt history.

## Tools and Models Used
- GitHub Copilot (Grok Code Fast 1)
- VS Code with GitHub Copilot extension
- .NET 8 SDK
- No MCP servers used

## Insights and Recommendations
- Prompt patterns that provide detailed, step-by-step instructions with specific file paths and requirements work best, as they guide the implementation precisely without ambiguity.
- Prompts requiring iteration, such as refining validation rules for different frameworks, benefited from user feedback and incremental adjustments to make the rules more flexible.
- For future Copilot-driven projects, start with a clear scaffolding prompt to establish the project structure, then iterate on features with specific test cases or examples to ensure robustness.
- Use prompt logs to track changes and maintain a history, which helps in debugging and documenting the development process.
- Incorporate validation and testing early in the prompts to catch issues promptly, as manual testing revealed runtime errors that needed fixes.