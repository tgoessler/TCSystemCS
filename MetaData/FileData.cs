// *******************************************************************************
// 
//  *******   ***   ***               *
//     *     *     *                  *
//     *    *      *                *****
//     *    *       ***  *   *   **   *    **    ***
//     *    *          *  * *   *     *   ****  * * *
//     *     *         *   *      *   * * *     * * *
//     *      ***   ***    *     **   **   **   *   *
//                         *
// *******************************************************************************
//  see https://github.com/tgoessler/TCSystemCS for details.
//  Copyright (C) 2003 - 2026 Thomas Goessler. All Rights Reserved.
// *******************************************************************************
// 
//  TCSystem is the legal property of its developers.
//  Please refer to the COPYRIGHT file distributed with this source distribution.
// 
// *******************************************************************************

#region Usings

using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

#endregion

namespace TCSystem.MetaData;

/// <summary>Represents the core file data stored for an image: file name, dimensions, orientation, and capture date.</summary>
/// <param name="_fileName">The image file name.</param>
/// <param name="_width">The image width in pixels.</param>
/// <param name="_height">The image height in pixels.</param>
/// <param name="_orientation">The stored image orientation.</param>
/// <param name="_dateTaken">The date and time the image was taken.</param>
public readonly struct FileData(string _fileName, int _width, int _height, OrientationMode _orientation,
                                DateTimeOffset _dateTaken) : IEquatable<FileData>
{
#region Public

    /// <inheritdoc />
    public override bool Equals(object obj)
    {
        return obj is FileData other && Equals(other);
    }

    /// <inheritdoc />
    public bool Equals(FileData other)
    {
        return string.Equals(FileName, other.FileName, StringComparison.Ordinal) &&
               Width == other.Width &&
               Height == other.Height &&
               Orientation == other.Orientation &&
               DateTaken.ToUnixTimeSeconds().Equals(other.DateTaken.ToUnixTimeSeconds());
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            int hashCode = FileName.GetHashCode();
            hashCode = (hashCode * 397) ^ Width.GetHashCode();
            hashCode = (hashCode * 397) ^ Height.GetHashCode();
            hashCode = (hashCode * 397) ^ Orientation.GetHashCode();
            hashCode = (hashCode * 397) ^ DateTaken.GetHashCode();
            return hashCode;
        }
    }

    /// <summary>Serializes the file data to compact JSON.</summary>
    /// <returns>The serialized value.</returns>
    public string ToJsonString()
    {
        return ToJson().ToString(Formatting.None);
    }

    /// <summary>Serializes the file data to indented JSON.</summary>
    /// <returns>The formatted JSON.</returns>
    public override string ToString()
    {
        return ToJson().ToString(Formatting.Indented);
    }

    /// <summary>Deserializes file data from JSON.</summary>
    /// <param name="jsonString">The JSON object to deserialize.</param>
    /// <returns>The deserialized value, or <see langword="default" /> for null or empty input.</returns>
    public static FileData FromJsonString(string jsonString)
    {
        return string.IsNullOrEmpty(jsonString) ? default : FromJson(JObject.Parse(jsonString));
    }

    /// <summary>Serializes file data values to a compact JSON array.</summary>
    /// <param name="fileDataList">The values to serialize.</param>
    /// <returns>The serialized array.</returns>
    public static string ToJsonStringArray(IEnumerable<FileData> fileDataList)
    {
        var array = new JArray(fileDataList.Select(data => data.ToJson()));
        return array.ToString(Formatting.None);
    }

    /// <summary>Deserializes file data values from a JSON array.</summary>
    /// <param name="jsonString">The JSON array to deserialize.</param>
    /// <returns>The values, or an empty sequence for null or empty input.</returns>
    public static IEnumerable<FileData> FromJsonStringArray(string jsonString)
    {
        if (string.IsNullOrEmpty(jsonString))
        {
            return Array.Empty<FileData>();
        }

        JArray array = JArray.Parse(jsonString);
        return array.Select(v => FromJson((JObject)v));
    }

    /// <summary>Determines whether two values are equal.</summary>
    public static bool operator ==(FileData lhs, FileData rhs)
    {
        return lhs.Equals(rhs);
    }

    /// <summary>Determines whether two values are not equal.</summary>
    public static bool operator !=(FileData lhs, FileData rhs)
    {
        return !lhs.Equals(rhs);
    }

    /// <summary>Gets the image file name, or an empty string when undefined.</summary>
    public string FileName => _fileName ?? string.Empty;

    /// <summary>Gets the image width in pixels.</summary>
    public int Width => _width;

    /// <summary>Gets the image height in pixels.</summary>
    public int Height => _height;

    /// <summary>Gets the stored image orientation.</summary>
    public OrientationMode Orientation => _orientation;

    /// <summary>Gets the date and time the image was taken, trimmed to whole seconds.</summary>
    public DateTimeOffset DateTaken => _dateTaken == default ? Image.InvalidDateTaken : _dateTaken.Trim(TimeSpan.TicksPerSecond);

    /// <summary>Gets whether a date taken has been set.</summary>
    public bool IsDateTimeSet => DateTaken != Image.InvalidDateTaken;

#endregion

#region Internal

    internal static FileData FromJson(JObject jsonObject)
    {
        if (jsonObject == null)
        {
            return default;
        }

        return new(
            (string)jsonObject["file_name"],
            (int?)jsonObject["width"] ?? 0,
            (int?)jsonObject["height"] ?? 0,
            (OrientationMode)((int?)jsonObject["orientation"] ?? (int)OrientationMode.Undefined),
            DateTimeHelper.FromJson((JObject)jsonObject["date_taken"])
        );
    }

    internal JObject ToJson()
    {
        var obj = new JObject
        {
            ["file_name"] = FileName,
            ["width"] = Width,
            ["height"] = Height,
            ["orientation"] = (int)Orientation
        };

        if (IsDateTimeSet)
        {
            obj["date_taken"] = DateTimeHelper.ToJson(DateTaken);
        }

        return obj;
    }

#endregion
}
