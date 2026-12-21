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

namespace TCSystem.MetaDataDB;

internal class DB2Constants
{
#region Internal

    internal const string Version10 = "1.0";
    internal const string Version11 = "1.1";
    internal const string Version12 = "1.2";
    internal const string Version13 = "1.3";
    internal const string CurrentVersion = Version13;

    internal const string TableKeyValues = "KeyValues";
    internal const string TableFiles = "Files";
    internal const string TablePersons = "Persons";
    internal const string TableTags = "Tags";
    internal const string TableLocations = "Locations";
    internal const string TableFileData = "FileData";
    internal const string TableFileFaces = "FileFaces";
    internal const string TableFileTags = "FileTags";
    internal const string TableFileLocations = "FileLocations";
    internal const string TableNotThisPerson = "NotThisPerson";

    internal const string IdKey = "Key";
    internal const string IdValue = "Value";

    internal const string IdFileId = "FileId";
    internal const string IdTagId = "TagId";
    internal const string IdPersonId = "PersonId";
    internal const string IdLocationId = "LocationId";
    internal const string IdFaceId = "FaceId";

    internal const string IdFileName = "FileName";
    internal const string IdDateModified = "DateModified";
    internal const string IdProcessingInfo = "ProcessingInfo";

    internal const string IdTag = "Tag";

    internal const string IdCountry = "Country";
    internal const string IdProvince = "Province";
    internal const string IdCity = "City";
    internal const string IdStreet = "Street";
    internal const string IdLatitude = "Latitude";
    internal const string IdLongitude = "Longitude";
    internal const string IdAltitude = "Altitude";

    internal const string IdName = "Name";
    internal const string IdEmailDigest = "EmailDigest";
    internal const string IdLiveId = "LiveId";
    internal const string IdSourceId = "SourceId";

    internal const string IdRectangleX = "RectangleX";
    internal const string IdRectangleY = "RectangleY";
    internal const string IdRectangleW = "RectangleW";
    internal const string IdRectangleH = "RectangleH";
    internal const string IdFaceMode = "FaceMode";
    internal const string IdFaceQuality = "FaceQuality";
    internal const string IdVisible = "Visible";
    internal const string IdFaceDescriptor = "FaceDescriptor";

    internal const string IdWidth = "Width";
    internal const string IdHeight = "Height";
    internal const string IdDateTaken = "DateTaken";
    internal const string IdOrientation = "Orientation";

    internal const char EscapeCharacter = '?';
    internal const string LikeEscape = "ESCAPE '?'";

    internal const string FilterDate = "Date";
    internal const string FilterFaceId = "FaceId";
    internal const string FilterFile = "File";
    internal const string FilterLocation = "Location";
    internal const string FilterName = "Name";
    internal const string FilterTag = "Tag";
    internal const string FilterNumPersons = "NumPersons";

#endregion

#region Protected

    protected DB2Constants() { }

    protected static readonly string[] _filters =
    [
        FilterDate,
        FilterFaceId,
        FilterFile,
        FilterLocation,
        FilterName,
        FilterTag,
        FilterNumPersons
    ];

#endregion
}