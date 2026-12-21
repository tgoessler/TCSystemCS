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
using TCSystem.MetaData;

#endregion

namespace TCSystem.MetaDataDB;

/// <summary>Defines read and query operations for a metadata database.</summary>
public interface IDB2Read
{
#region Public

    /// <summary>Gets the number of stored files.</summary>
    /// <returns>The total number of stored files.</returns>
    long GetNumFiles();

    /// <summary>Gets the number of distinct tags.</summary>
    /// <returns>The total number of stored tags.</returns>
    long GetNumTags();

    /// <summary>Gets the number of stored people.</summary>
    /// <returns>The total number of stored person records.</returns>
    long GetNumPersons();

    /// <summary>Gets the number of stored locations.</summary>
    /// <returns>The total number of stored location records.</returns>
    long GetNumLocations();

    /// <summary>Gets the number of stored faces.</summary>
    /// <returns>The total number of stored face records.</returns>
    long GetNumFaces();

    /// <summary>Gets the number of automatically detected faces.</summary>
    /// <returns>The total number of faces whose detector mode is not <see cref="FaceMode.Undefined" />.</returns>
    long GetNumAutoDetectedFaces();

    /// <summary>Gets file data matching an optional SQL like filter.</summary>
    /// <param name="filter">Optional file path prefix filter, or <see langword="null" /> to return all files.</param>
    /// <returns>Matching file data ordered by capture date descending.</returns>
    IList<FileData> GetAllFilesLike(string filter = null);

    /// <summary>Gets tags matching an optional SQL like filter.</summary>
    /// <param name="filter">Optional substring filter (spaces act as wildcards), or <see langword="null" /> to return all tags.</param>
    /// <returns>Matching tags ordered alphabetically.</returns>
    IList<string> GetAllTagsLike(string filter = null);

    /// <summary>Gets matching tags ordered by the newest associated file.</summary>
    /// <param name="filter">Optional substring filter (spaces act as wildcards), or <see langword="null" /> to return all tags.</param>
    /// <returns>Matching tags ordered by associated image capture date.</returns>
    IList<string> GetAllTagsLikeOrderByNewestFile(string filter = null);

    /// <summary>Gets addresses matching an optional SQL like filter.</summary>
    /// <param name="filter">Optional substring filter matched against country, province, city, or street (spaces act as wildcards), or <see langword="null" /> to return all addresses.</param>
    /// <returns>Matching distinct addresses ordered by country, province, city, and street.</returns>
    IList<Address> GetAllAddressesLike(string filter = null);

    /// <summary>Gets person names matching an optional SQL like filter.</summary>
    /// <param name="filter">Optional substring filter (spaces act as wildcards), or <see langword="null" /> to return all person names.</param>
    /// <returns>Matching person names ordered alphabetically.</returns>
    IList<string> GetAllPersonNamesLike(string filter = null);

    /// <summary>Gets all stored locations.</summary>
    /// <returns>All locations linked to stored files.</returns>
    IList<Location> GetAllLocations();

    /// <summary>Gets the distinct years represented by image dates.</summary>
    /// <returns>Distinct years represented by stored image capture dates, ordered descending.</returns>
    IList<DateTimeOffset> GetAllYears();

    /// <summary>Gets processing information for every stored file.</summary>
    /// <returns>File name and processing flag pairs ordered by capture date descending.</returns>
    IList<(string FileName, ProcessingInfos ProcessingInfo)> GetAllProcessingInformation();

    /// <summary>Gets every stored file and its modification date.</summary>
    /// <returns>A dictionary mapping each full file name to its stored modification date.</returns>
    IDictionary<string, DateTimeOffset> GetAllFileAndModifiedDates();

    /// <summary>Gets flattened face information, optionally restricted to visible faces.</summary>
    /// <param name="visibleOnly"><see langword="true" /> to return only visible faces; <see langword="false" /> to return all faces with descriptors.</param>
    /// <returns>Flattened face information records.</returns>
    IList<FaceInfo> GetAllFaceInfos(bool visibleOnly);

    /// <summary>Gets the metadata for a file, or <see langword="null" /> when it is absent.</summary>
    /// <param name="fileName">The full file name.</param>
    /// <returns>The image metadata, or <see langword="null" /> when the file is absent.</returns>
    Image GetMetaData(string fileName);

    /// <summary>Gets the core file data for a file, or <see langword="null" /> when it is absent.</summary>
    /// <param name="fileName">The full file name.</param>
    /// <returns>The core file data, or <see langword="null" /> when the file is absent.</returns>
    FileData? GetFileData(string fileName);

    /// <summary>Gets the location associated with a file.</summary>
    /// <param name="fileName">The full file name.</param>
    /// <returns>The associated location, or <see langword="null" /> when the file is absent or has no location set.</returns>
    Location GetLocation(string fileName);

    /// <summary>Gets the stored modification date for a file.</summary>
    /// <param name="fileName">The full file name.</param>
    /// <returns>The stored modification date, or <see cref="DateTimeOffset.MinValue" /> when the file is absent.</returns>
    DateTimeOffset GetDateModified(string fileName);

    /// <summary>Gets the stored orientation for a file.</summary>
    /// <param name="fileName">The full file name.</param>
    /// <returns>The stored orientation, or <see cref="OrientationMode.Undefined" /> when the file is absent.</returns>
    OrientationMode GetOrientation(string fileName);

    /// <summary>Gets a person by name.</summary>
    /// <param name="name">The person name.</param>
    /// <returns>The matching person, or <see langword="null" /> when absent.</returns>
    Person GetPersonFromName(string name);

    /// <summary>Gets a person's identifier by name.</summary>
    /// <param name="name">The person name.</param>
    /// <returns>The person identifier, or <see cref="Constants.InvalidId" /> when absent.</returns>
    long GetPersonIdFromName(string name);

    /// <summary>Gets a person by identifier.</summary>
    /// <param name="personId">The persistent person identifier.</param>
    /// <returns>The matching person, or <see langword="null" /> when absent.</returns>
    Person GetPersonFromId(long personId);

    /// <summary>Gets the file and person tag associated with a face identifier.</summary>
    /// <param name="faceId">The persistent face identifier.</param>
    /// <param name="visibleOnly"><see langword="true" /> to match only visible faces; <see langword="false" /> to match any face.</param>
    /// <returns>The matching file data and person tag, or <see langword="null" /> when absent or filtered out.</returns>
    FileAndPersonTag GetFileAndPersonTagFromFaceId(long faceId, bool visibleOnly);

    /// <summary>Gets the number of files associated with a tag.</summary>
    /// <param name="tag">The tag prefix to match.</param>
    /// <returns>The number of matching files.</returns>
    long GetNumFilesOfTag(string tag);

    /// <summary>Gets the number of files taken in a year.</summary>
    /// <param name="year">A timestamp identifying the calendar year, or <see cref="Image.InvalidDateTaken" /> for undated files.</param>
    /// <returns>The number of matching files.</returns>
    long GetNumFilesOfYear(DateTimeOffset year);

    /// <summary>Gets the number of files associated with a person.</summary>
    /// <param name="person">The person name.</param>
    /// <returns>The number of matching files.</returns>
    long GetNumFilesOfPerson(string person);

    /// <summary>Gets the number of files matching an address.</summary>
    /// <param name="address">The address fields to match.</param>
    /// <param name="useProvinceAlsoIfEmpty"><see langword="true" /> to include an empty province value in the filter; <see langword="false" /> to ignore it when empty.</param>
    /// <returns>The number of matching files.</returns>
    long GetNumFilesOfAddress(Address address, bool useProvinceAlsoIfEmpty);

    /// <summary>Gets the number of files matching a folder path prefix, including subfolders.</summary>
    /// <param name="folder">The folder path prefix to match, or <see langword="null" /> to count all files.</param>
    /// <returns>The number of matching files.</returns>
    long GetNumFilesOfFolder(string folder);

    /// <summary>Gets file data associated with a tag.</summary>
    /// <param name="tag">The tag prefix to match.</param>
    /// <returns>Matching file data ordered by capture date descending.</returns>
    IList<FileData> GetFilesOfTag(string tag);

    /// <summary>Gets file data for images taken in a year.</summary>
    /// <param name="year">A timestamp identifying the calendar year, or <see cref="Image.InvalidDateTaken" /> for undated files.</param>
    /// <returns>Matching file data ordered by capture date descending.</returns>
    IList<FileData> GetFilesOfYear(DateTimeOffset year);

    /// <summary>Gets file data associated with a person.</summary>
    /// <param name="person">The person name.</param>
    /// <returns>Matching file data ordered by capture date descending.</returns>
    IList<FileData> GetFilesOfPerson(string person);

    /// <summary>Gets file data matching an address.</summary>
    /// <param name="address">The address fields to match.</param>
    /// <param name="useProvinceAlsoIfEmpty"><see langword="true" /> to include an empty province value in the filter; <see langword="false" /> to ignore it when empty.</param>
    /// <returns>Matching file data ordered by capture date descending.</returns>
    IList<FileData> GetFilesOfAddress(Address address, bool useProvinceAlsoIfEmpty);

    /// <summary>Gets file data matching a folder path prefix, including subfolders.</summary>
    /// <param name="folder">The folder path prefix to match, or <see langword="null" /> to return all files.</param>
    /// <returns>Matching file data ordered by capture date descending.</returns>
    IList<FileData> GetFilesOfFolder(string folder);

    /// <summary>Searches file metadata using the supplied filter text.</summary>
    /// <param name="searchFilter">Filter expression supporting optional keys (<c>File=</c>, <c>Date=</c>, <c>Location=</c>, <c>Name=</c>, <c>Tag=</c>, <c>FaceId=</c>, <c>NumPersons=</c>) combined with <c>&amp;</c> or <c>|</c>, or plain text matched across all fields.</param>
    /// <returns>Matching file data ordered by capture date descending.</returns>
    IList<FileData> SearchForFiles(string searchFilter);

    /// <summary>Gets file and person tag associations for a person.</summary>
    /// <param name="name">The person name.</param>
    /// <param name="visibleOnly"><see langword="true" /> to return only visible faces; <see langword="false" /> to return all faces.</param>
    /// <returns>Matching file data and person tag associations ordered by capture date descending.</returns>
    IList<FileAndPersonTag> GetFileAndPersonTagsOfPerson(string name, bool visibleOnly);

    /// <summary>Gets, for each face identifier, the person identifiers rejected as matches.</summary>
    /// <returns>A dictionary from face identifiers to rejected person identifiers.</returns>
    IDictionary<long, IList<long>> GetNotThisPersonInformation();

    /// <summary>Enables faster SQLite settings that reduce durability guarantees.</summary>
    void EnableUnsafeMode();

    /// <summary>Restores the default durable SQLite settings and compacts writable databases via <c>VACUUM</c> when leaving unsafe mode.</summary>
    void EnableDefaultMode();

    /// <summary>Gets the metadata database schema version.</summary>
    string Version { get; }

#endregion
}