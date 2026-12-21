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
using System.Linq;
using TCSystem.MetaData;
using static TCSystem.MetaData.Tests.TestData;

#endregion

namespace TCSystem.MetaDataDB.Tests;

public static class TestData
{
#region Public

    public const string FileNameZero = "C:\\Photos\\Folder1\\01 foto.jpeg";
    public const string FileName1 = "C:\\Photos\\Folder1\\02 foto.jpeg";
    public const string FileName2 = "C:\\Photos\\Folder2\\03 foto.jpeg";

    public const string Tag1 = "01 Urlaub";
    public const string Tag2 = "02 Geburtstag";
    public const string Tag3 = "03 Ostern";

    public static readonly Face Face1 = new(Constants.InvalidId, Rectangle.FromFloat(10, 10, 100, 100), FaceMode.DlibFront, FaceQuality.Normal, true,
        Enumerable.Repeat(new FixedPoint64(1), 128).ToArray());

    public static readonly Face Face2 = new(Constants.InvalidId, Rectangle.FromFloat(15, 17, 90, 70), FaceMode.Undefined, FaceQuality.Good, false,
        Enumerable.Repeat(new FixedPoint64(2), 128).ToArray());

    public static readonly Face Face3 = new(Constants.InvalidId, Rectangle.FromFloat(17, 15, 70, 90), FaceMode.DlibCnn, FaceQuality.Poor, true,
        Enumerable.Repeat(new FixedPoint64(3), 128).ToArray());

    public static readonly Person Person1 = new(Constants.InvalidId, "01 Thomas", "thomas@email.com", "123", "456");
    public static readonly Person Person2 = new(Constants.InvalidId, "02 Sabine", "sabine@email.com", "789", "012");
    public static readonly Person Person3 = new(Constants.InvalidId, "03 Laura", "Laura@email.com", "456", "234");


    public static readonly PersonTag PersonTag1 = new(Person1, Face1);
    public static readonly PersonTag PersonTag2 = new(Person2, Face2);

    public static readonly DateTimeOffset DateZero = new DateTime(1971, 1, 1, 0, 0, 0, DateTimeKind.Local);
    public static readonly DateTimeOffset Date1 = new DateTime(1972, 11, 23, 8, 10, 1, DateTimeKind.Local);
    public static readonly DateTimeOffset Date2 = new DateTime(1975, 5, 12, 16, 50, 27, DateTimeKind.Local);

    public static readonly Image ImageInvalidDate = new(Constants.InvalidId, FileNameZero + "Invalid", ProcessingInfos.None, 0, 0, OrientationMode.Normal,
        Image.InvalidDateTaken, "", null, Array.Empty<PersonTag>(), Array.Empty<string>());

    public static readonly Image ImageZero = new(Constants.InvalidId, FileNameZero, ProcessingInfos.None, 0, 0, OrientationMode.Normal,
        DateZero, "", null, Array.Empty<PersonTag>(), Array.Empty<string>());

    public static readonly Image Image1 = new(Constants.InvalidId, FileName1, ProcessingInfos.DlibCnnFaceDetection1000, 100, 100,
        OrientationMode.MirrorVertical, Date1, "", Location1, new[] { PersonTag1 }, new[] { Tag1, Tag2 });

    public static readonly Image Image11 = new(Constants.InvalidId, FileName1 + "1", ProcessingInfos.DlibCnnFaceDetection1000, 100, 100,
        OrientationMode.MirrorVertical, Date1, "", Location1, new[] { PersonTag1 }, new[] { Tag1, Tag2 });

    public static readonly Image Image2 = new(Constants.InvalidId, FileName2, ProcessingInfos.DlibCnnFaceDetection2000, 200, 200,
        OrientationMode.MirrorHorizontal,
        Date2, "", Location2, new[] { PersonTag1, PersonTag2 }, new[] { Tag1, Tag2, Tag3 });

    public static readonly Image Image21 = new(Constants.InvalidId, FileName2 + "1", ProcessingInfos.DlibCnnFaceDetection2000, 200, 200,
        OrientationMode.MirrorHorizontal,
        Date2, "", Location2, new[] { PersonTag1, PersonTag2 }, new[] { Tag1, Tag2, Tag3 });

    public static readonly FileData FileDataInvalidDate = new(ImageInvalidDate.FileName, ImageInvalidDate.Width, ImageInvalidDate.Height, ImageInvalidDate.Orientation, ImageInvalidDate.DateTaken);
    public static readonly FileData FileDataZero = new(ImageZero.FileName, ImageZero.Width, ImageZero.Height, ImageZero.Orientation, ImageZero.DateTaken);
    public static readonly FileData FileData1 = new(Image1.FileName, Image1.Width, Image1.Height, Image1.Orientation, Image1.DateTaken);
    public static readonly FileData FileData11 = new(Image11.FileName, Image11.Width, Image11.Height, Image11.Orientation, Image11.DateTaken);
    public static readonly FileData FileData2 = new(Image2.FileName, Image2.Width, Image2.Height, Image2.Orientation, Image2.DateTaken);

#endregion
}