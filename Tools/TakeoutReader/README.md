# TCSystem.Tools.TakeoutReader

Console application that reads a Google Takeout `records.json` file and searches for candidate GPS coordinates for
images missing a location in the metadata database.

## Usage

```bash
dotnet run --project Tools/TakeoutReader/TCSystem.Tools.TakeoutReader.csproj -- <records.json> <database>
```

The tool opens the database in read only mode (`MetaDataDB.Factory.CreateRead`) and does not modify it. For each image
without a location whose timestamp is within one hour of the nearest phone location record (including records with an
unspecified form factor), it writes the matching file, timestamps, time difference, and coordinates to `takeout.log`
(up to 10 MB per log file). For `SON*` file names during local daylight saving time, the image timestamp is adjusted by
one hour before matching.

## Repository Development

Repository-wide prerequisites, targets, dependencies, and build instructions are maintained in the
[main README](../../README.md).
