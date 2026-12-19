////////////////////////////////////////////////////////////////////////////////
// WARNING:                                                                   //
// This is a generated file. It should not be edited directly.                //
// See the Generators/ directory to view the source generation module.        //
////////////////////////////////////////////////////////////////////////////////

using Godot;
using System;
using System.IO;
using System.Text;

namespace Rusty.ActionGraph.Serialization;

/// <summary>
/// A utility for parsing binary files as FileElement objects.
/// </summary>
internal static class BinaryParser
{
    /* Constants. */
    private static readonly byte[] MagicBytes = [0xDF, 0xD8, 0x41, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private const string Version = "1.0";
    
    /* Public methods. */
    /// <summary>
    /// Parse an entire binary file.
    /// </summary>
    public static FileElement Parse(string path)
    {
        return Parse(File.ReadAllBytes(path));
    }
   
    /// <summary>
    /// Parse an entire binary file.
    /// </summary>
    public static FileElement Parse(byte[] data)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        using MemoryStream stream = new(data, false);
        using BinaryReader reader = new(stream);

        ReadMagic(reader);
        ReadVersion(reader);

        Element element = ReadElement(reader);

        if (element is not FileElement file)
            throw new FormatException($"Expected root element to be 'file', got '{element.ElementName}'.");

        if (stream.Position != stream.Length)
            throw new FormatException($"Trailing data after 'file' element at offset 0x{stream.Position:X}.");

        return file;
    }
    
    /* Private methods. */
    /// <summary>
    /// Read the magic header.
    /// </summary>
    private static void ReadMagic(BinaryReader reader)
    {
        byte[] magic = ReadBytes(reader, (uint)MagicBytes.Length);

        for (int i = 0; i < MagicBytes.Length; i++)
        {
            if (magic[i] != MagicBytes[i])
                throw new FormatException("Invalid magic header.");
        }
    }
    
    /// <summary>
    /// Read the format version.
    /// </summary>
    private static void ReadVersion(BinaryReader reader)
    {
        string version = ReadString(reader);

        if (version != Version)
            throw new FormatException($"Unsupported version '{version}', expected '{Version}'.");
    }
    
    /// <summary>
    /// Read an element.
    /// </summary>
    private static Element ReadElement(BinaryReader reader)
    {
        // Instantiate element of correct type.
        int index = reader.ReadByte();
        if (index >= 31)
            throw FormatError(reader, $"Invalid element index {index}.");

        Element element = Instantiate(index);

        // Read attributes.
        for (int i = 0; i < element.AttributeCount; i++)
        {
            Type attributeType = element.TypeOfAttribute(i);
            
            if (attributeType == typeof(bool))
                element.SetAttribute(i, ReadBool(reader));
            else if (attributeType == typeof(uint))
                element.SetAttribute(i, ReadUint(reader));
            else if (attributeType == typeof(int))
                element.SetAttribute(i, ReadInt(reader));
            else if (attributeType == typeof(double))
                element.SetAttribute(i, ReadDouble(reader));
            else if (attributeType == typeof(string))
                element.SetAttribute(i, ReadString(reader));
            else if (attributeType == typeof(Color))
                element.SetAttribute(i, ReadColor(reader));
            else
                throw new InvalidOperationException($"Invalid attribute type '{attributeType.Name}'.");
        }
        
        // Read children.
        if (element.AllowsChildren)
        {
            uint childCount = ReadUint(reader);
            for (int i = 0; i < childCount; i++)
            {
                Element child = ReadElement(reader);
                element.AddChild(child);
            }
        }

        return element;
    }
    
    /// <summary>
    /// Instantiate an element of some type, using its index.
    /// </summary>
    public static Element Instantiate(int index) => index switch
    {
        0 => new FileElement(),
        1 => new LanguageDefinitionElement(),
        2 => new MetadataElement(),
        3 => new InstructionDefinitionElement(),
        4 => new ParameterDefinitionElement(),
        5 => new NodeDefinitionElement(),
        6 => new OptionDefinitionElement(),
        7 => new ChoiceDefinitionElement(),
        8 => new TupleDefinitionElement(),
        9 => new ListDefinitionElement(),
        10 => new FormDefinitionElement(),
        11 => new FieldDefinitionElement(),
        12 => new PortDefinitionElement(),
        13 => new SubgraphDefinitionElement(),
        14 => new StartPointElement(),
        15 => new NodeElement(),
        16 => new OptionElement(),
        17 => new ChoiceElement(),
        18 => new TupleElement(),
        19 => new ListElement(),
        20 => new FormElement(),
        21 => new FieldElement(),
        22 => new LocalizedValueElement(),
        23 => new PortElement(),
        24 => new MemoElement(),
        25 => new FrameElement(),
        26 => new SubgraphElement(),
        27 => new InputElement(),
        28 => new OutputElement(),
        29 => new EdgeElement(),
        30 => new JointElement(),
        _ => throw new ArgumentException($"Unknown element '{index}'.", nameof(index))
    };
    
    /// <summary>
    /// Read a boolean value.
    /// </summary>
    private static bool ReadBool(BinaryReader reader)
    {
        if (reader.BaseStream.Position == reader.BaseStream.Length)
            throw new EndOfStreamException($"Unexpected end of stream while reading boolean.");

        byte value = reader.ReadByte();
        if (value == 0x00)
            return false;
        else if (value == 0x01)
            return true;
        else
            throw FormatError(reader, $"Invalid boolean value '{value}'.");
    }
    
    /// <summary>
    /// Read an ULEB128 value.
    /// </summary>
    private static uint ReadUint(BinaryReader reader)
    {
        uint result = 0;
        int shift = 0;
        byte @byte;
        do
        {
            if (reader.BaseStream.Position == reader.BaseStream.Length)
                throw new EndOfStreamException($"Unexpected end of stream while reading ULEB128.");

            if (shift >= 7 * 5)
                throw FormatError(reader, "Size of ULEB128 exceeds size of Uint32.");

            @byte = reader.ReadByte();
            if (shift == 7 * 4 && (@byte & 0xF0) != 0)
                throw FormatError(reader, "Invalid final byte of ULEB128.");

            result |= (uint)((@byte & 0x7F) << shift);
            shift += 7;
        }
        while ((@byte & 0x80) != 0);

        return result;
    }
    
    /// <summary>
    /// Read an SLEB128 value.
    /// </summary>
    private static int ReadInt(BinaryReader reader)
    {
        const int size = 32;
        int result = 0;
        int shift = 0;
        byte @byte;
        do
        {
            if (reader.BaseStream.Position == reader.BaseStream.Length)
                throw new EndOfStreamException($"Unexpected end of stream while reading SLEB128.");

            if (shift >= 7 * 5)
                throw FormatError(reader, "Size of SLEB128 exceeds size of Int32.");

            @byte = reader.ReadByte();
            if (shift == 7 * 4 && (@byte & 0x70) != 0 && (@byte & 0x70) != 0x70)
                throw FormatError(reader, "Invalid final byte of SLEB128.");

            result |= (@byte & 0x7F) << shift;
            shift += 7;
        }
        while ((@byte & 0x80) != 0);

        if ((shift < size) && ((@byte & 0x40) != 0))
            result |= ~0 << shift;
 
        return result;
    }
    
    /// <summary>
    /// Read an IEEE 754 Binary64 (little-endian) value.
    /// </summary>
    private static double ReadDouble(BinaryReader reader)
    {
        ulong bits = reader.ReadUInt64();
        return BitConverter.UInt64BitsToDouble(bits);
    }
    
    /// <summary>
    /// Read a length-prefixed string value.
    /// </summary>
    private static string ReadString(BinaryReader reader)
    {
        uint length = ReadUint(reader);
        if (length > reader.BaseStream.Length - reader.BaseStream.Position)
            throw new EndOfStreamException($"String of {length} bytes exceeds remaining data.");

        byte[] bytes = ReadBytes(reader, length);
        if (bytes.Length != length)
            throw new EndOfStreamException("Unexpected end of stream while reading string.");

        return Encoding.UTF8.GetString(bytes);
    }
    
    /// <summary>
    /// Read an RGBA8 color value.
    /// </summary>
    private static Color ReadColor(BinaryReader reader)
    {
        if (4 > reader.BaseStream.Length - reader.BaseStream.Position)
            throw new EndOfStreamException($"Unexpected end of stream while reading RGBA8 color.");

        byte r = reader.ReadByte();
        byte g = reader.ReadByte();
        byte b = reader.ReadByte();
        byte a = reader.ReadByte();
        return new Color(r, g, b, a);
    }
    
    /// <summary>
    /// Read a number of bytes.
    /// </summary>
    private static byte[] ReadBytes(BinaryReader reader, uint count)
    {
        byte[] bytes = reader.ReadBytes((int)count);

        if (bytes.Length != count)
            throw new EndOfStreamException("Unexpected end of stream.");

        return bytes;
    }
    
    private static FormatException FormatError(BinaryReader reader, string message)
        => new($"At 0x{reader.BaseStream.Position:X}: {message}");
}