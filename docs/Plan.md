# Symark PDF - plan

## MVP
- [X] User can open a PDF document.
- [X] User can zoom in and out
- [ ] User can add text to the document.
- [ ] User can change the font family, weight, style and size of text.
- [ ] User can change the line spacing of text.
- [ ] User can add ✓ and ✗ marks.
- [ ] User can highlight parts of the document.
- [ ] User can move and delete added objects.
- [ ] User can select multiple objects and move, delete or restyle them at once.
- [ ] User can undo and redo every change (Ctrl+Z / Ctrl+Y).
- [ ] User's work is saved automatically (at most the last 3 seconds can be lost).
- [ ] User can export the document to PDF.

## Before release
- [ ] Add THIRD-PARTY-NOTICES.txt with licenses of all libraries.

## Later
- User can use keyboard shortcuts (e.g. Ctrl+T adds text).
- User can customize the toolbar (hide tools or move them).
- UI elements keep the same visual size on HD and 2K screens.

## Entities
- PdfDocument: file path, pages
- Page: page number, width, height, objects
- PageObject (common for all added objects): page, X, Y, width, height
    - TextObject: text, font family, font weight, font style, font size, line height
    - MarkObject: kind (✓ or ✗)
    - HighlightObject: color