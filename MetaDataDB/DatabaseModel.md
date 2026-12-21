# TCSystem.MetaDataDB Database Model

This document describes the SQLite schema created and managed by `TCSystem.MetaDataDB` (schema version `1.3`, defined in
[`DB2Instance.cs`](DB2Instance.cs) and [`DB2Constants.cs`](DB2Constants.cs)).

## Entity Relationship Diagram

```mermaid
erDiagram
    KeyValues {
        TEXT Key UK "NOT NULL"
        TEXT Value "NOT NULL"
    }

    Files {
        INTEGER FileId PK
        TEXT FileName UK "NOT NULL"
        TEXT DateModified "ISO 8601 local"
        INTEGER ProcessingInfo "ProcessingInfos flags"
    }

    FileData {
        INTEGER FileId FK,UK "ON DELETE CASCADE"
        INTEGER Width
        INTEGER Height
        INTEGER Orientation "OrientationMode enum"
        TEXT DateTaken "ISO 8601 local"
    }

    Persons {
        INTEGER PersonId PK
        TEXT Name UK "NOT NULL"
        TEXT EmailDigest
        TEXT LiveId
        TEXT SourceId
    }

    FileFaces {
        INTEGER FaceId PK
        INTEGER FileId FK "ON DELETE CASCADE"
        INTEGER PersonId "Logical ref to Persons"
        INTEGER RectangleX "FixedPoint32 raw"
        INTEGER RectangleY "FixedPoint32 raw"
        INTEGER RectangleW "FixedPoint32 raw"
        INTEGER RectangleH "FixedPoint32 raw"
        INTEGER FaceMode "DEFAULT 0"
        INTEGER FaceQuality "DEFAULT 0"
        INTEGER Visible "DEFAULT 1"
        BLOB FaceDescriptor "128 FixedPoint64 raw CSV"
    }

    NotThisPerson {
        INTEGER FaceId FK "ON DELETE CASCADE"
        INTEGER PersonId FK "ON DELETE CASCADE"
    }

    Tags {
        INTEGER TagId PK
        TEXT Tag UK
    }

    FileTags {
        INTEGER FileId FK "ON DELETE CASCADE"
        INTEGER TagId FK "NOT NULL, ON DELETE CASCADE"
    }

    Locations {
        INTEGER LocationId PK
        TEXT Country
        TEXT Province
        TEXT City
        TEXT Street
    }

    FileLocations {
        INTEGER FileId FK "ON DELETE CASCADE"
        INTEGER LocationId "NOT NULL, logical ref to Locations"
        TEXT Latitude "GpsPosition string"
        TEXT Longitude "GpsPosition string"
        TEXT Altitude "FixedPoint32 raw string"
    }

    Files ||--|| FileData : "has metadata"
    Files ||--o{ FileFaces : "has faces"
    Persons ||--o{ FileFaces : "assigned to"
    FileFaces ||--o{ NotThisPerson : "rejects"
    Persons ||--o{ NotThisPerson : "rejected for"
    Files ||--o{ FileTags : "tagged with"
    Tags ||--o{ FileTags : "applied to"
    Files ||--o| FileLocations : "has location"
    Locations ||--o{ FileLocations : "address for"
```

## Tables

### `KeyValues`

Stores database level settings.

| Column  | SQLite Type | Constraints       | Description                                                                   |
|---------|-------------|-------------------|-------------------------------------------------------------------------------|
| `Key`   | `TEXT`      | `NOT NULL UNIQUE` | Setting name. Currently stores `'Version'`.                                   |
| `Value` | `TEXT`      | `NOT NULL`        | Setting value. Holds the active schema version (`'1.3'`).                     |

### `Files`

Master table for tracked image files.

| Column           | SQLite Type | Constraints       | Description                                                                   |
|------------------|-------------|-------------------|-------------------------------------------------------------------------------|
| `FileId`         | `INTEGER`   | `PRIMARY KEY`     | Persistent file identifier (`Image.Id`).                                      |
| `FileName`       | `TEXT`      | `NOT NULL UNIQUE` | Full image file path.                                                         |
| `DateModified`   | `TEXT`      |                   | File modification timestamp formatted with `DateTimeOffset.ToString("s")`.    |
| `ProcessingInfo` | `INTEGER`   |                   | Bit flags from `TCSystem.MetaData.ProcessingInfos`.                           |

### `FileData`

One to one core image attributes for each row in `Files`.

| Column        | SQLite Type | Constraints                                   | Description                                                        |
|---------------|-------------|-----------------------------------------------|--------------------------------------------------------------------|
| `FileId`      | none        | `REFERENCES Files(FileId) ON DELETE CASCADE`  | Associated file identifier (unique via `index_fileid_to_data`).    |
| `Width`       | `INTEGER`   |                                               | Image width in pixels.                                             |
| `Height`      | `INTEGER`   |                                               | Image height in pixels.                                            |
| `Orientation` | `INTEGER`   |                                               | `TCSystem.MetaData.OrientationMode` enum value.                    |
| `DateTaken`   | `TEXT`      |                                               | Capture timestamp formatted with `DateTimeOffset.ToString("s")`.   |

### `Persons`

Distinct people referenced by detected or tagged faces.

| Column        | SQLite Type | Constraints       | Description                                                                   |
|---------------|-------------|-------------------|-------------------------------------------------------------------------------|
| `PersonId`    | `INTEGER`   | `PRIMARY KEY`     | Persistent person identifier (`Person.Id`).                                   |
| `Name`        | `TEXT`      | `NOT NULL UNIQUE` | Person display name (`""` for the reserved empty person row).                 |
| `EmailDigest` | `TEXT`      |                   | Optional email digest identifier.                                             |
| `LiveId`      | `TEXT`      |                   | Optional Live identifier.                                                     |
| `SourceId`    | `TEXT`      |                   | Optional external source identifier.                                          |

### `FileFaces`

Detected and tagged faces belonging to an image.

| Column           | SQLite Type | Constraints                                  | Description                                                                                          |
|------------------|-------------|----------------------------------------------|------------------------------------------------------------------------------------------------------|
| `FaceId`         | `INTEGER`   | `PRIMARY KEY`                                | Persistent face identifier (`Face.Id`).                                                              |
| `FileId`         | none        | `REFERENCES Files(FileId) ON DELETE CASCADE` | Owning file identifier.                                                                              |
| `PersonId`       | `INTEGER`   |                                              | Logical reference to `Persons(PersonId)` (`1` for unnamed faces).                                    |
| `RectangleX`     | `INTEGER`   |                                              | Normalized face rectangle X (`FixedPoint32.RawValue`).                                               |
| `RectangleY`     | `INTEGER`   |                                              | Normalized face rectangle Y (`FixedPoint32.RawValue`).                                               |
| `RectangleW`     | `INTEGER`   |                                              | Normalized face rectangle width (`FixedPoint32.RawValue`).                                           |
| `RectangleH`     | `INTEGER`   |                                              | Normalized face rectangle height (`FixedPoint32.RawValue`).                                          |
| `FaceMode`       | `INTEGER`   | `DEFAULT 0`                                  | `TCSystem.MetaData.FaceMode` detector enum value (`Undefined = 0`).                                  |
| `FaceQuality`    | `INTEGER`   | `DEFAULT 0`                                  | `TCSystem.MetaData.FaceQuality` enum (`Normal = 0`, `Poor = 1`, `Good = 2`, `Unusable = 3`, `Excellent = 4`). |
| `Visible`        | `INTEGER`   | `DEFAULT 1`                                  | `1` when visible to consumers, `0` when hidden.                                                      |
| `FaceDescriptor` | `BLOB`      |                                              | Comma separated raw `FixedPoint64` values (128 entries) or `""` when absent.                         |

### `NotThisPerson`

Negative match records stating that a specific face does not belong to a specific person.

| Column     | SQLite Type | Constraints                                         | Description                                                        |
|------------|-------------|-----------------------------------------------------|--------------------------------------------------------------------|
| `FaceId`   | none        | `REFERENCES FileFaces(FaceId) ON DELETE CASCADE`    | Rejected face identifier.                                          |
| `PersonId` | none        | `REFERENCES Persons(PersonId) ON DELETE CASCADE`    | Person identifier excluded for that face.                          |

When a face is updated in `FileFaces` with a non empty `PersonId` (not equal to `Constants.EmptyPersonId`), all
`NotThisPerson` rows for that `FaceId` are removed.

### `Tags`

Distinct text tags.

| Column  | SQLite Type | Constraints   | Description                      |
|---------|-------------|---------------|----------------------------------|
| `TagId` | `INTEGER`   | `PRIMARY KEY` | Persistent tag identifier.       |
| `Tag`   | `TEXT`      |               | Unique text tag value.           |

### `FileTags`

Many to many join table linking `Files` and `Tags`.

| Column   | SQLite Type | Constraints                                           | Description               |
|----------|-------------|-------------------------------------------------------|---------------------------|
| `FileId` | none        | `REFERENCES Files(FileId) ON DELETE CASCADE`          | Associated file ID.       |
| `TagId`  | `INTEGER`   | `NOT NULL REFERENCES Tags(TagId) ON DELETE CASCADE`   | Associated tag ID.        |

### `Locations`

Distinct address records shared across files.

| Column       | SQLite Type | Constraints   | Description                                                       |
|--------------|-------------|---------------|-------------------------------------------------------------------|
| `LocationId` | `INTEGER`   | `PRIMARY KEY` | Persistent location identifier (`1` for the reserved empty row).  |
| `Country`    | `TEXT`      |               | Country name.                                                     |
| `Province`   | `TEXT`      |               | Province or state name.                                           |
| `City`       | `TEXT`      |               | City name.                                                        |
| `Street`     | `TEXT`      |               | Street address.                                                   |

### `FileLocations`

Associates each file with a `Locations` row and optional GPS coordinates.

| Column       | SQLite Type | Constraints                                  | Description                                                              |
|--------------|-------------|----------------------------------------------|--------------------------------------------------------------------------|
| `FileId`     | none        | `REFERENCES Files(FileId) ON DELETE CASCADE` | Associated file identifier.                                              |
| `LocationId` | `INTEGER`   | `NOT NULL`                                   | Logical reference to `Locations(LocationId)` (`1` when address is empty).|
| `Latitude`   | `TEXT`      |                                              | `GpsPosition.ToString()` representation, or `""` when unset.             |
| `Longitude`  | `TEXT`      |                                              | `GpsPosition.ToString()` representation, or `""` when unset.             |
| `Altitude`   | `TEXT`      |                                              | `FixedPoint32.RawValue` (invariant culture string), or `""` when unset.  |

## Indexes

| Index Name                   | Table           | Columns    | Uniqueness |
|------------------------------|-----------------|------------|------------|
| `index_filename_to_fileid`   | `Files`         | `FileName` | `UNIQUE`   |
| `index_fileid_to_data`       | `FileData`      | `FileId`   | `UNIQUE`   |
| `index_name_to_person_id`    | `Persons`       | `Name`     | `UNIQUE`   |
| `index_fileid_to_faces`      | `FileFaces`     | `FileId`   | Non unique |
| `index_tag_to_tag_id`        | `Tags`          | `Tag`      | `UNIQUE`   |
| `index_fileid_to_tags`       | `FileTags`      | `FileId`   | Non unique |
| `index_fileid_to_locations`  | `FileLocations` | `FileId`   | Non unique |

## Reserved Sentinel Rows and Cleanup

- On initial writable open, `DB2` seeds:
  - `Persons` row `PersonId = 1` (`Constants.EmptyPersonId`) with empty strings for unnamed faces.
  - `Locations` row `LocationId = 1` (`Constants.EmptyLocationId`) for `Location.NoLocation`.
- Orphan cleanup happens lazily on writable instances when `GetNumFilesOfTag`, `GetNumFilesOfPerson`, or
  `GetNumFilesOfAddress` returns `0`; the corresponding unused `Tags`, `Persons`, or `Locations` row is deleted.

## Schema Version History

When opened in writable mode, `DB2Instance` upgrades older schemas sequentially inside a transaction:

| Transition     | Migration Changes                                                                       |
|----------------|-----------------------------------------------------------------------------------------|
| New database   | Inserts `KeyValues('Version', '1.3')` and creates all tables and indexes.               |
| `1.0` -> `1.1` | Adds `FileFaces.FaceMode` (`DEFAULT 0`) and resets `Files.ProcessingInfo` to `0`.       |
| `1.1` -> `1.2` | Adds `FileFaces.Visible` (`DEFAULT 1`).                                                 |
| `1.2` -> `1.3` | Adds `FileFaces.FaceQuality` (`DEFAULT 0`).                                             |
| Other version  | Drops all core data tables, sets version to `'1.3'`, and recreates the schema.          |

## SQLite Runtime Settings

`DB2Instance` configures each opened connection with:

- `AppContext` switch `Microsoft.Data.Sqlite.Pre10TimeZoneHandling = true`
- `PRAGMA synchronous = NORMAL` (or `OFF` while `EnableUnsafeMode()` is active)
- `PRAGMA cache_size = 104857600`
- `PRAGMA temp_store = MEMORY`
- `PRAGMA locking_mode = NORMAL`
- `PRAGMA journal_mode = WAL` (writable connections only)
- Calling `EnableDefaultMode()` after `EnableUnsafeMode()` runs `VACUUM` on writable connections.
- In default mode, the connection is periodically closed and reopened every 100 transactions.
