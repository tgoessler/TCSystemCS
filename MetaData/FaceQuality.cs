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

namespace TCSystem.MetaData;

/// <summary>Classifies how suitable a detected face is for finding visually similar faces.</summary>
/// <remarks>
///     <para>
///         The semantic scale from least to most suitable is <see cref="Unusable" />, <see cref="Poor" />,
///         <see cref="Normal" />, <see cref="Good" />, and <see cref="Excellent" />.
///     </para>
/// </remarks>
public enum FaceQuality
{
    /// <summary>The face has normal suitability for finding similar faces.</summary>
    Normal = 0,

    /// <summary>The face has poor suitability for finding similar faces.</summary>
    Poor = 1,

    /// <summary>The face has good suitability for finding similar faces.</summary>
    Good = 2,

    /// <summary>The face is classified as unusable for finding similar faces.</summary>
    Unusable = 3,

    /// <summary>The face has excellent suitability for finding similar faces.</summary>
    Excellent = 4
}
