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

using Microsoft.Data.Sqlite;
using TCSystem.MetaData;

#endregion

namespace TCSystem.MetaDataDB;

internal static class DB2QueryHelper
{
#region Public

    public const string SelectFileDataColumns =
        $"{DB2Constants.TableFiles}.{DB2Constants.IdFileName}, " +
        $"{DB2Constants.TableFileData}.{DB2Constants.IdWidth}, " +
        $"{DB2Constants.TableFileData}.{DB2Constants.IdHeight}, " +
        $"{DB2Constants.TableFileData}.{DB2Constants.IdOrientation}, " +
        $"{DB2Constants.TableFileData}.{DB2Constants.IdDateTaken}";

    public static FileData ReadFileData(SqliteDataReader reader, int startIndex = 0)
    {
        return new(
            reader.GetString(startIndex),
            reader.GetInt32(startIndex + 1),
            reader.GetInt32(startIndex + 2),
            (OrientationMode)reader.GetInt32(startIndex + 3),
            reader.GetDateTimeOffset(startIndex + 4));
    }

#endregion
}
