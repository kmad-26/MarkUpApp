# MarkUpApp

MarkUpApp is a web-based notebook/notecard management
application designed to help users create, categorize,
organize, and retrieve written information.

The application takes inspiration from notebook/flashcard
indexing systems, Quizlet, and Discord's forum-style channels,
providing a centralized workspace for managing personal notes.

## Features

### Notecard Management
- Create, edit, view, and delete Notecards.
- Store titles and multiline written content.
- Search Notecards by title or content.
- Sort Notecards by creation date, modification date, or title.

### Group Management
- Create and manage Groups for organizing Notecards.
- Support parent and child Group relationships.
- Assign Notecards to specific Groups.

### Tag Management
- Create, edit, and delete reusable Tags.
- Assign multiple Tags to a single Notecard.
- Reuse Tags across multiple Notecards.

## Functionalities

- A Group can contain multiple Notecards.
- A Group can contain multiple child Groups.
- A Notecard can belong to one Group or remain unassigned.
- A Notecard can have multiple Tags.
- A Tag can be associated with multiple Notecards.
- NoteTag implements the many-to-many relationship
  between Notecards and Tags.

## Prerequisites

- Microsoft Visual Studio
- ASP.NET and web development workload
- Compatible .NET SDK
- SQL Server or SQL Server LocalDB




Currently in active development, as a learning project.
