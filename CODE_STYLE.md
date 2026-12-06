# Code Styles and Quality

- All of the code for this project is nested under `namespace erezg.hauntedHouse`. This is the root namespace.
(e.g. `Assets/Scripts/erezg.hauntedHouse/Player/Actions/` → `erezg.hauntedHouse.Player.Actions`).

- Unless specified otherwise, assume every component is an empty class. Do not add methods, properties or fields.
- Ignore any code inside the `_3DStealthGame` folder for any guidance on code formatting, quality and practices.

- namespace declaration will have opening curly brace an the fallowing line. Classes, methods, ifs,
  else, loops, and any other scoped snippet that require opening brace will place it at the declaration line.  closing braces for the last class in a namespace will fallow the closing brace for  the namespace itself. other closing braces are placed in a new line (e.g.  

`namespace xx.yy `
`{`
`class Enemy : superclass {`
`   int method(){`
`   /// body`
`     if(condition){`
`       //do something`
`     }`
`     else{`
`       while(n!done){`
`         //loop body`
`       } while`
`     } else`
`   }//method `
`}}// class Enemy, namespace xx.yy`

)
- Prefer guard clauses over nested conditionals. Prefer placing 
  return without braces on the same line as the guarding if.
- Prefer foreach over for whenever possible.
- Prefer to define properties as public with private 
  setters.
- Prefer to use events over polling whenever working 
  with Unity's input system.
- Prefer to define properties as public with private setters.

- Prefer to use Hash ID's when working with animator parameters. Store those ID's in a read-only private field.
- Prefer calling GetComponent inside Awake and OnSetup methods. Fallow the GetComponent call with a non null assertion and
  log a LogError message if the assertion fails.

- Prefer `UnityAction` over `Action`, including for event types; always use the `event` keyword.
- Every event gets a static `Raise<EventName>()` invoker method; handlers are named `On<EventName>`.