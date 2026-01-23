# MonoHistory

The **Command History** in Rhino is a core tool for professional workflows.  
Unfortunately, the macOS version of Rhino does not meet my needs, so I wrote my own version - **MonoHistory**.  

MonoHistory is a lightweight panel (native on macOS) that renders the command history as HTML styled with CSS.  
The CSS can be modified and reloaded on the fly.

---

## Features
- Displays Rhino’s command history in a dockable panel  
- Renders content as HTML with customizable CSS  
- CSS file is created on first run and recreated if deleted  
- Live reload support for quick iteration  

Currently, only selectors for numbers and the keyword **`Command:`** are implemented - more may follow.

---

## Installation

1. Download the latest `.macrhi` release from [Releases](../../releases).  
2. Drag and Drop the `.macrhi` file in the Rhino view.
3. Restart Rhino and run `MonoHistory`

The default CSS file is created automatically in your Rhino user data folder.  
You can edit this file directly and reload it from the command options.

---

## Screenshots

**MonoHistory panel in action**  
![MonoHistory panel](docs/Screenshot.01.png)

**Customize with CSS - edit and live reload**  
![CSS reload](docs/Screenshot.02.png)


---

## Default CSS

```css
body {
    font: 14px Menlo, monospace;
    margin: 8px;
    color: #111;
    background-color: #e7e7e7;
}

#log {
    font-family: inherit;
    white-space: pre-wrap;
    overflow-wrap: anywhere;
    word-break: break-word;
}
/* Numbers */
.num {
    font-family: inherit;
    font-weight: bold;
    color:rgb(22, 58, 203);
}
/* 'Command' string */
.cmd {
    font-family: inherit;
    color: #b00000;
    font-weight: bold;
}
```