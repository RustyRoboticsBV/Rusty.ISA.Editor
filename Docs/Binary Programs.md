<!--
 WARNING:                                                                   
 This is a generated file. It should not be edited directly.                
 See the Generators/ directory to view the source generation module.        
-->

# Binary Program Format
The *Binary ActionGraph Program* file format is one of the supported formats for expressing a graph program. It uses the extension `.agp.bin`.
Compared to the [XML-based format](<XML Programs.md>), it is much more compact but non-readable. This can make it a more suitable format for large graphs.
The format does NOT reduce the size of the compiled game compared to the XML-based format, as both formats are imported into an identical resource.
Each file describes a single program graph, containing all of its elements, edges, metadata and definitions.

## General Rules
- The document must follow the rules outlined in the [schema](Schema.md).
- The format always begins with:
  - The format signature: `DF D8 41 47 0D 0A 1A 0A`.
  - The format version `string`.
  - The root element.

## Data types
The format defines five primary data types:
- `bool`: a boolean value, where `0x00` represents `false` and `0x01` represents `true`.
- `uint`: an unsigned integer of any bytesize, in ULEB128 encoding.
- `int`: a signed integer of any bytesize, in SLEB128 encoding.
- `string`: a length-prefixed UTF-8 string. The length is encoded as a `uint`, which is followed by the UTF-8 string of that length.
- `color`: a RGBA8 color value.

## Element structure
Elements are encoded as:
- A `uint` containing the element type index.
- The attribute values, using the order and types from the schema. All attributes must appear.
- If the element can have child elements:
  - A `uint` containing the number of children.
  - The encoded children.