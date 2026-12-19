<!--
 WARNING:                                                                   
 This is a generated file. It should not be edited directly.                
 See the Generators/ directory to view the source generation module.        
-->

# XML Program Format
The *XML ActionGraph Program* file format is one of the supported formats for expressing a graph program. It uses the extension `.agp.xml`.
Compared to the [binary format](<Binary Programs.md>), it is less compact but human-readable. This makes it more suitable for debugging and version control.
The format does NOT increase the size of the compiled game compared to the binary format, as both formats are imported into an identical resource.
Each file describes a single program graph, containing all of its elements, edges, metadata and definitions.

## General Rules
- The document must be valid XML.
- The document must follow the rules outlined in the [schema](Schema.md).
- The inner text of elements is never used for values - only for child elements. Values are always stored in attributes.


## Data Types
As XML does not have types, attribute values are encoded as strings:

|Type|Examples|
|-|-|
|bool|`"true"`, `"false"`|
|uint|`"123"`|
|int|`"100"`, `"-2"`|
|string|`"Hello, world!"`|
|color|`"#FF0000FF"`|

---