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
using TCSystem.Util;

#endregion

namespace TCSystem.MetaData;

/// <summary>Associates image file data with a person tag.</summary>
/// <param name="_fileData">The image file data.</param>
/// <param name="_personTag">The associated person tag.</param>
public sealed class FileAndPersonTag(FileData _fileData, PersonTag _personTag) : IEquatable<FileAndPersonTag>
{
#region Public

    /// <inheritdoc />
    public override bool Equals(object obj)
    {
        return EqualsUtil.Equals(this, obj as FileAndPersonTag, EqualsImp);
    }

    /// <inheritdoc />
    public bool Equals(FileAndPersonTag other)
    {
        return EqualsUtil.Equals(this, other, EqualsImp);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            int hashCode = FileData.GetHashCode();
            hashCode = (hashCode * 397) ^ (PersonTag != null ? PersonTag.GetHashCode() : 0);
            return hashCode;
        }
    }

    /// <summary>Serializes the association to compact JSON.</summary>
    /// <returns>The serialized association.</returns>
    public string ToJsonString()
    {
        return ToJson().ToString(Formatting.None);
    }

    /// <summary>Serializes the association to indented JSON.</summary>
    /// <returns>The formatted JSON.</returns>
    public override string ToString()
    {
        return ToJson().ToString(Formatting.Indented);
    }

    /// <summary>Deserializes an association from JSON.</summary>
    /// <param name="jsonString">The JSON to deserialize.</param>
    /// <returns>The association, or <see langword="null" /> for null or empty input.</returns>
    public static FileAndPersonTag FromJsonString(string jsonString)
    {
        return string.IsNullOrEmpty(jsonString) ? null : FromJson(JObject.Parse(jsonString));
    }

    /// <summary>Serializes associations to a compact JSON array.</summary>
    /// <param name="fileAndPersonTags">The associations to serialize.</param>
    /// <returns>The serialized array.</returns>
    public static string ToJsonStringArray(IEnumerable<FileAndPersonTag> fileAndPersonTags)
    {
        var array = new JArray(fileAndPersonTags.Select(fpt => fpt.ToJson()));
        return array.ToString(Formatting.None);
    }

    /// <summary>Deserializes associations from a JSON array.</summary>
    /// <param name="jsonString">The JSON array to deserialize.</param>
    /// <returns>The associations, or an empty sequence for null or empty input.</returns>
    public static IEnumerable<FileAndPersonTag> FromJsonStringArray(string jsonString)
    {
        if (string.IsNullOrEmpty(jsonString))
        {
            return Array.Empty<FileAndPersonTag>();
        }

        JArray array = JArray.Parse(jsonString);
        return array.Select(v => FromJson((JObject)v));
    }

    /// <summary>Gets the image file data.</summary>
    public FileData FileData => _fileData;

    /// <summary>Gets the associated person tag.</summary>
    public PersonTag PersonTag => _personTag;

#endregion

#region Internal

    internal static FileAndPersonTag FromJson(JObject jsonObject)
    {
        return new(
            FileData.FromJson((JObject)jsonObject["file_data"]),
            PersonTag.FromJson((JObject)jsonObject["person_tag"])
        );
    }

    internal JObject ToJson()
    {
        var obj = new JObject
        {
            ["file_data"] = FileData.ToJson(),
            ["person_tag"] = PersonTag?.ToJson()
        };

        return obj;
    }

#endregion

#region Private

    private bool EqualsImp(FileAndPersonTag other)
    {
        return FileData.Equals(other.FileData) &&
               Equals(PersonTag, other.PersonTag);
    }

#endregion
}