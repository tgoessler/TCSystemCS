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
using NUnit.Framework;

#endregion

namespace TCSystem.MetaData.Tests;

[TestFixture]
public class FileDataTests
{
    [Test]
    public void EqualsTest()
    {
        FileData data1 = TestData.FileData1;
        var copyOfData1 = new FileData(data1.FileName, data1.Width, data1.Height, data1.Orientation, data1.DateTaken);
        var subSecondCopy = new FileData(data1.FileName, data1.Width, data1.Height, data1.Orientation, data1.DateTaken.AddMilliseconds(500));
        var differentDate = new FileData(data1.FileName, data1.Width, data1.Height, data1.Orientation, data1.DateTaken.AddSeconds(1));
        var differentFile = new FileData("other", data1.Width, data1.Height, data1.Orientation, data1.DateTaken);
        var differentWidth = new FileData(data1.FileName, data1.Width + 1, data1.Height, data1.Orientation, data1.DateTaken);
        var differentHeight = new FileData(data1.FileName, data1.Width, data1.Height + 1, data1.Orientation, data1.DateTaken);
        var differentOrientation = new FileData(data1.FileName, data1.Width, data1.Height, OrientationMode.RotateCw90, data1.DateTaken);

        Assert.That(data1.Equals(data1), Is.True);
        Assert.That(data1.Equals(copyOfData1), Is.True);
        Assert.That(data1.Equals(subSecondCopy), Is.True);
        Assert.That(data1.Equals((object)copyOfData1), Is.True);
        Assert.That(data1 == copyOfData1, Is.True);
        Assert.That(data1 != copyOfData1, Is.False);
        Assert.That(data1.Equals(differentDate), Is.False);
        Assert.That(data1.Equals(differentFile), Is.False);
        Assert.That(data1.Equals(differentWidth), Is.False);
        Assert.That(data1.Equals(differentHeight), Is.False);
        Assert.That(data1.Equals(differentOrientation), Is.False);
        Assert.That(data1 == TestData.FileData2, Is.False);
        Assert.That(data1 != TestData.FileData2, Is.True);
        Assert.That(data1.Equals(TestData.FileDataZero), Is.False);
        Assert.That(data1.Equals(null), Is.False);
        Assert.That(data1, Is.Not.EqualTo(string.Empty));
        Assert.That(default(FileData).Equals(TestData.FileDataZero), Is.True);
    }

    [Test]
    public void FileDataTest()
    {
        FileData data1 = TestData.FileData1;
        Assert.That(data1.FileName, Is.EqualTo("file1"));
        Assert.That(data1.Width, Is.EqualTo(100));
        Assert.That(data1.Height, Is.EqualTo(200));
        Assert.That(data1.Orientation, Is.EqualTo(OrientationMode.Normal));
        Assert.That(data1.DateTaken, Is.EqualTo(new DateTimeOffset(new DateTime(1972, 11, 23, 8, 10, 1, DateTimeKind.Local))));
        Assert.That(data1.IsDateTimeSet, Is.True);

        var withMilliseconds = new FileData("file1", 100, 200, OrientationMode.Normal, data1.DateTaken.AddMilliseconds(789));
        Assert.That(withMilliseconds.DateTaken, Is.EqualTo(data1.DateTaken));

        FileData zero = TestData.FileDataZero;
        Assert.That(zero.FileName, Is.EqualTo(string.Empty));
        Assert.That(zero.Width, Is.EqualTo(0));
        Assert.That(zero.Height, Is.EqualTo(0));
        Assert.That(zero.Orientation, Is.EqualTo(OrientationMode.Undefined));
        Assert.That(zero.DateTaken, Is.EqualTo(Image.InvalidDateTaken));
        Assert.That(zero.IsDateTimeSet, Is.False);

        FileData def = default;
        Assert.That(def.FileName, Is.EqualTo(string.Empty));
        Assert.That(def.Width, Is.EqualTo(0));
        Assert.That(def.Height, Is.EqualTo(0));
        Assert.That(def.Orientation, Is.EqualTo(OrientationMode.Undefined));
        Assert.That(def.DateTaken, Is.EqualTo(Image.InvalidDateTaken));
        Assert.That(def.IsDateTimeSet, Is.False);
    }

    [Test]
    public void FromJsonStringArrayTest()
    {
        var items = new[] { TestData.FileData1, TestData.FileData2, TestData.FileDataZero };
        string json = FileData.ToJsonStringArray(items);
        FileData[] parsed = FileData.FromJsonStringArray(json).ToArray();
        Assert.That(parsed.Length, Is.EqualTo(3));
        Assert.That(parsed[0], Is.EqualTo(TestData.FileData1));
        Assert.That(parsed[1], Is.EqualTo(TestData.FileData2));
        Assert.That(parsed[2], Is.EqualTo(TestData.FileDataZero));

        FileData[] empty = FileData.FromJsonStringArray("").ToArray();
        Assert.That(empty.Length, Is.EqualTo(0));
    }

    [Test]
    public void FromJsonStringTest()
    {
        string ToJson(FileData d)
        {
            return d.ToJsonString();
        }

        Func<string, FileData> fromJson = FileData.FromJsonString;

        TestUtil.FromJsonStringTest(TestData.FileData1, ToJson, fromJson);
        TestUtil.FromJsonStringTest(TestData.FileData2, ToJson, fromJson);
        TestUtil.FromJsonStringTest(TestData.FileDataZero, ToJson, fromJson);
        Assert.That(FileData.FromJsonString(""), Is.EqualTo(default(FileData)));
        Assert.That(FileData.FromJsonString(null), Is.EqualTo(default(FileData)));
    }

    [Test]
    public void GetHashCodeTest()
    {
        FileData data1 = TestData.FileData1;
        var copyOfData1 = new FileData(data1.FileName, data1.Width, data1.Height, data1.Orientation, data1.DateTaken);
        var subSecondCopy = new FileData(data1.FileName, data1.Width, data1.Height, data1.Orientation, data1.DateTaken.AddMilliseconds(500));

        TestUtil.GetHashCodeTest(TestData.FileDataZero, TestData.FileData1,
            TestData.FileData2, copyOfData1);
        Assert.That(subSecondCopy.GetHashCode(), Is.EqualTo(data1.GetHashCode()));
        Assert.That(default(FileData).GetHashCode(), Is.EqualTo(TestData.FileDataZero.GetHashCode()));
    }

    [Test]
    public void ToJsonStringArrayTest()
    {
        var items = new[] { TestData.FileData1, TestData.FileData2 };
        string json = FileData.ToJsonStringArray(items);
        Assert.That(json, Is.Not.Empty);
        Assert.That(json, Does.StartWith("["));
    }

    [Test]
    public void ToJsonStringTest()
    {
        string json = TestData.FileData1.ToJsonString();
        Assert.That(json, Is.Not.Empty);
    }

    [Test]
    public void ToStringTest()
    {
        string str = TestData.FileData1.ToString();
        Assert.That(str, Is.Not.Empty);
        Assert.That(str, Does.Contain("file1"));
    }
}
