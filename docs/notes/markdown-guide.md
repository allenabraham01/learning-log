# Markdown Guide

A quick reference for writing Markdown on GitHub. Each section shows the **syntax** to type, then the **result** it produces. Everything here works in a `README.md`, pull requests and issues.

**Preview in VS Code:** `Ctrl+Shift+V` opens the formatted view. `Ctrl+K` then `V` opens it side by side with your text.

---

## 1. Headings

```markdown
# Heading 1 (page title, use once)
## Heading 2
### Heading 3
```

- Keep a **space** after the `#`.
- More `#` symbols make a smaller heading, down to `######`.

## 2. Paragraphs and line breaks

```markdown
First paragraph.

Second paragraph.

A line that ends with two spaces  
continues on the next line.
```

- Separate paragraphs with a **blank line**.
- Lines typed one under another with no blank line **run together** into one paragraph.
- To force a new line, end the line with two spaces or a backslash `\`.

## 3. Text styles

```markdown
**Bold Text**
*Italic Text*
***Bold and Italic***
~~Strikethrough Text~~
```

**Bold Text**
*Italic Text*
***Bold and Italic***
~~Strikethrough Text~~

(These four lines run together because they have no blank line between them. Add a blank line or two trailing spaces to split them.)

## 4. Block quotes

```markdown
> Block Quote
> continues here
```

> Block Quote
> continues here

## 5. Code

Inline code uses one backtick on each side. A code block uses three backticks on their own line above and below, with the language after the first three.

````markdown
`this is code`

```js
let x = 5; // this is a code block
```
````

`this is code`

```js
let x = 5; // this is a code block
```

Common language names: `bash`, `powershell`, `csharp`, `json`, `yaml`, `sql`, `html`.

## 6. Dividers

```markdown
***
---
___
```

- All three draw the same horizontal line.
- Leave a **blank line above** `---`, or the text above it becomes a heading.

## 7. Lists

```markdown
- Bullet
- Bullet
  - Indented (two spaces)

1. Numbered
2. Numbered
```

- Bullet
- Bullet
  - Indented (two spaces)

1. Numbered
2. Numbered

## 8. Task lists

```markdown
- [x] Task 1 (done)
- [ ] Task 2
- [ ] Task 3
```

- [x] Task 1 (done)
- [ ] Task 2
- [ ] Task 3

In issues and pull requests the boxes can be ticked by clicking them.

## 9. Links and images

```markdown
[Github Link](https://github.com/allenabraham01/linkedin-learning-github)

![Whale Image](https://example.com/whale.jpg)
![Logo](images/logo.png)
```

- A link is `[words that show](address)`.
- An image is the same with a `!` in front. The words in `[ ]` are the **alt text**, shown if the image fails to load and read out by screen readers.
- Images stored in your repo use their path, e.g. `images/logo.png`.

[Github Link](https://github.com/allenabraham01/linkedin-learning-github)

## 10. Tables

```markdown
| Name    | Role      | Location |
|---------|-----------|----------|
| Alice   | Developer | NYC      |
| Bob     | Designer  | LA       |
| Charlie | PM        | London   |
```

| Name    | Role      | Location |
|---------|-----------|----------|
| Alice   | Developer | NYC      |
| Bob     | Designer  | LA       |
| Charlie | PM        | London   |

- The second row of dashes is required. It separates the header from the body.
- Columns don't need to line up in your text, it just looks tidier.
- Align a column with colons in that row: `:---` left, `:---:` centre, `---:` right.

## 11. Footnotes

```markdown
This is a footnote[^1]. Another footnote[^2].

[^1]: Reference One
[^2]: Reference Two
```

This is a footnote[^1]. Another footnote[^2].

[^1]: Reference One
[^2]: Reference Two

- The `[^1]` in the text becomes a small superscript number.
- The definitions can sit anywhere in the file. GitHub shows them in a list at the **bottom** of the page, with a link back up.

## 12. Alerts

```markdown
> [!NOTE]
> Note Text

> [!IMPORTANT]
> Important Text

> [!WARNING]
> Warning Text
```

> [!NOTE]
> Note Text

> [!IMPORTANT]
> Important Text

> [!WARNING]
> Warning Text

- Also available: `[!TIP]` and `[!CAUTION]`.
- The marker must be on the **first line** of the quote, and the text goes on the lines below it.

## 13. Diagrams with Mermaid

````markdown
```mermaid
flowchart TD
    A[Start] --> B{Decision?}
    B -->|Yes| C[Do Action]
    B -->|No| D[End]
```
````

```mermaid
flowchart TD
    A[Start] --> B{Decision?}
    B -->|Yes| C[Do Action]
    B -->|No| D[End]
```

- GitHub turns a code block marked `mermaid` into a diagram.
- `TD` means top-down. `[ ]` is a box, `{ }` is a decision diamond, and `-->` is an arrow. Text between `|` marks labels the arrow.

## 14. HTML in Markdown

- Basic HTML tags mix in with Markdown on GitHub.
- GitHub blocks some tags for safety and shows them as plain text instead: `title`, `textarea`, `style`, `script`, `iframe`, `xmp`, `noembed`, `noframes` and `plaintext`.
- Prefer Markdown where it exists, and use HTML only for things Markdown can't do.

## 15. Escaping special characters

Put a backslash before a symbol to show it as plain text instead of formatting.

```markdown
\*not italic\*
\# not a heading
```

\*not italic\*

## Quick reference

| You want | Type |
|----------|------|
| Heading | `## Heading` |
| Bold | `**text**` |
| Italic | `*text*` |
| Strikethrough | `~~text~~` |
| Quote | `> text` |
| Inline code | one backtick each side |
| Code block | three backticks above and below |
| Divider | `---` |
| Bullet | `- item` |
| Numbered | `1. item` |
| Task | `- [ ] item` |
| Link | `[text](url)` |
| Image | `![alt](url)` |
| Table | `\| a \| b \|` with a dash row under the header |
| Footnote | `[^1]` plus `[^1]: text` |
| Alert | `> [!NOTE]` then text on the next line |
| Diagram | a code block marked `mermaid` |