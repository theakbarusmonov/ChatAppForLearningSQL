// ...existing code...
# SQL Learning Assistant

Welcome to the **SQL Learning Assistant**! This is an interactive AI-powered command-line interface (CLI) application built with modern C# (.NET 10). It utilizes Microsoft Extensions for AI and Azure Inference endpoints (via GitHub Models) to create a dedicated, focused AI tutor designed exclusively to teach you SQL and relational database concepts.

## 📖 Overview

Learning SQL can be challenging when you have to heavily rely on static documentation or sift through generic search engine results. This project provides a conversational, local CLI tool where you can ask direct questions about SQL—ranging from basic queries to complex database architecture design.

The AI is strictly structured via a custom **System Prompt** to:
- Act purely as an Expert Database Administrator and SQL Instructor.
- Reject questions outside the scope of SQL and databases (like C#, history, or math).
- Always output clean, easily readable markdown templates with detailed explanations and practical code examples.

## Technologies Used

- **C# / .NET 10:** Core application framework powering the console interface and logic loops.
- **Microsoft.Extensions.AI:** For unified integration with AI chat models via the .NET ecosystem.
- **System.ClientModel:** Providing standard low-level client communication.
- **Azure Inference API (GitHub Models):** Hosting the LLM (Large Language Model) that powers the SQL Assistant.
- **.NET User Secrets:** Employed for secure API key and token management—keeping hardcoded credentials out of source control.

---

## Setup & Installation

### 1. Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download) installed.
- A GitHub account to generate a [Personal Access Token (Classic)](https://github.com/settings/tokens) for using GitHub Models.

### 2. Configure User Secrets
This project uses the `dotnet user-secrets` tool to manage your AI configuration. Run the following commands in the root of the project folder:

```powershell
# Initialize secrets (if not already done)
dotnet user-secrets init

# Set your model configuration
dotnet user-secrets set "Models:Name" "gpt-4o"

# Set your GitHub Classic Personal Access Token (No specific scopes required)
dotnet user-secrets set "Models:Token" "ghp_your_classic_token_here"
```

### 3. Build & Run
Run the application directly using the .NET CLI:
```powershell
dotnet run
```

---

## 📚 Usage Examples

When you launch the app, you will be greeted by the `WELCOME TO THE SQL LEARNING ASSISTANT` screen. From there, you can begin entering prompts. 

Here are some examples of what you can ask:

### Example 1: Basics
**You prompt:** `What is a LEFT JOIN?`
>*The AI will respond with a definition of a LEFT JOIN, followed by a concrete SQL code block and bulleted explanations of how it works compared to an INNER JOIN.*

### Example 2: Practical Query Help
**You prompt:** `How do I find the second highest salary from an Employee table?`
>*The AI will write an optimized query (using `ORDER BY`, `LIMIT`/`OFFSET`, or subqueries) and explain the logic step-by-step.*

### Example 3: Scope Enforcement
**You prompt:** `Can you write a C# function to sort an array?`
>*The AI will politely reject the request, reminding you that its sole objective is to assist with SQL and database-related topics.*

---

## 📝 Customizing the AI Persona
The instructions defining the AI's strict learning behavior are abstracted into a markdown file. If you wish to tweak how the AI responds, you can edit the prompt file located at:
`SystemPrompt/system-prompt.md`

(*Note: This file is automatically preserved and copied to your build output directory dynamically).*