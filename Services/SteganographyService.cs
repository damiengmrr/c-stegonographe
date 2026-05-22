using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace SteganoVault.Services;

public static class SteganographyService
{
    private const int LengthPrefixBits = 32;

    public static int GetCapacityCharacters(string inputPath)
    {
        using var image = Image.Load<Rgba32>(inputPath);
        int capacityBits = image.Width * image.Height * 3;
        int usableBits = capacityBits - LengthPrefixBits;
        return Math.Max(0, usableBits / 8);
    }

    public static void EncodeMessage(string inputPath, string outputPath, string message)
    {
        Encode(inputPath, outputPath, message);
    }

    public static string DecodeMessage(string inputPath)
    {
        return Decode(inputPath);
    }

    public static void Encode(string inputPath, string outputPath, string message)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
            throw new ArgumentException("Aucune image sélectionnée.");

        if (string.IsNullOrEmpty(message))
            throw new ArgumentException("Le message est vide.");

        using var image = Image.Load<Rgba32>(inputPath);

        byte[] messageBytes = Encoding.UTF8.GetBytes(message);
        int messageLength = messageBytes.Length;

        List<int> bits = new();

        for (int i = 31; i >= 0; i--)
            bits.Add((messageLength >> i) & 1);

        foreach (byte b in messageBytes)
        {
            for (int i = 7; i >= 0; i--)
                bits.Add((b >> i) & 1);
        }

        int capacity = image.Width * image.Height * 3;

        if (bits.Count > capacity)
            throw new InvalidOperationException("Le message est trop long pour cette image.");

        int bitIndex = 0;

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height && bitIndex < bits.Count; y++)
            {
                Span<Rgba32> row = accessor.GetRowSpan(y);

                for (int x = 0; x < row.Length && bitIndex < bits.Count; x++)
                {
                    Rgba32 pixel = row[x];

                    pixel.R = SetLeastSignificantBit(pixel.R, bits[bitIndex++]);

                    if (bitIndex < bits.Count)
                        pixel.G = SetLeastSignificantBit(pixel.G, bits[bitIndex++]);

                    if (bitIndex < bits.Count)
                        pixel.B = SetLeastSignificantBit(pixel.B, bits[bitIndex++]);

                    row[x] = pixel;
                }
            }
        });

        image.SaveAsPng(outputPath);
    }

    public static string Decode(string inputPath)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
            throw new ArgumentException("Aucune image sélectionnée.");

        using var image = Image.Load<Rgba32>(inputPath);

        List<int> bits = new();

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height; y++)
            {
                Span<Rgba32> row = accessor.GetRowSpan(y);

                for (int x = 0; x < row.Length; x++)
                {
                    Rgba32 pixel = row[x];

                    bits.Add(pixel.R & 1);
                    bits.Add(pixel.G & 1);
                    bits.Add(pixel.B & 1);
                }
            }
        });

        if (bits.Count < LengthPrefixBits)
            throw new InvalidOperationException("Image invalide ou non encodée.");

        int messageLength = 0;

        for (int i = 0; i < LengthPrefixBits; i++)
            messageLength = (messageLength << 1) | bits[i];

        if (messageLength <= 0)
            throw new InvalidOperationException("Aucun message caché trouvé.");

        int neededBits = LengthPrefixBits + messageLength * 8;

        if (neededBits > bits.Count)
            throw new InvalidOperationException("Message incomplet ou image invalide.");

        byte[] messageBytes = new byte[messageLength];

        for (int i = 0; i < messageLength; i++)
        {
            int value = 0;

            for (int j = 0; j < 8; j++)
                value = (value << 1) | bits[LengthPrefixBits + i * 8 + j];

            messageBytes[i] = (byte)value;
        }

        return Encoding.UTF8.GetString(messageBytes);
    }

    private static byte SetLeastSignificantBit(byte value, int bit)
    {
        return (byte)((value & 0xFE) | bit);
    }
}