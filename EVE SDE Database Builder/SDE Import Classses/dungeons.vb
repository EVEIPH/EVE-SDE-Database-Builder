Public Class dungeons
    Inherits SDEFilesBase
    Implements IImporter(Of dungeon)
    Implements IDatabaseImporter(Of dungeon)

    Public Const BaseFileName As String = "dungeons"

    Public Sub New(ByVal FileName As String, ByVal FilePath As String, ImportDatabase As Object)
        MyBase.New(FileName, FilePath, ImportDatabase)
    End Sub

    ''' <summary>
    ''' Imports the sde file into the database set in the constructor
    ''' </summary>
    Public Function ImportFile() As Dictionary(Of Long, dungeon) Implements IImporter(Of dungeon).ImportFile

        FileNameErrorTracker = BaseFileName

        Return ImportJSONlFile(Of dungeon)(SDEFilePath, Function(c) c._key)

    End Function

    ''' <summary>
    ''' Imports the SDE file into the database set in the constructor
    ''' </summary>
    ''' <param name="Params">What the row location is and whether to insert the data or not (for bulk import)</param>
    Public Sub InsertDatatoDatabase(Records As Dictionary(Of Long, dungeon), ByVal Params As ImportParameters) _
        Implements IDatabaseImporter(Of dungeon).InsertDatatoDatabase
        FileNameErrorTracker = BaseFileName
        If Records.Count = 0 And Params.InsertRecords Then Exit Sub

        Dim DataFields As List(Of DBField)
        Dim Count As Long = 0

        ' Build table
        Dim Table As New List(Of DBTableField) From {
            New DBTableField("dungeonID", FieldType.int_type, 0, True),
            New DBTableField("archetypeID", FieldType.int_type, 0, True),
            New DBTableField("description", FieldType.text_type, MaxFieldLen, True),
            New DBTableField("factionID", FieldType.int_type, 0, True),
            New DBTableField("gameplayDescription", FieldType.text_type, MaxFieldLen, True),
            New DBTableField("name", FieldType.varchar_type, 100, True)
        }

        Call UpdateDB.CreateTable(TableName, Table)

        Table = New List(Of DBTableField) From {
            New DBTableField("dungeonID", FieldType.int_type, 0, True),
            New DBTableField("allowedShipID", FieldType.int_type, 0, True)
        }

        Call UpdateDB.CreateTable("dungeonsAllowedShipsIDs", Table)

        ' Create indexes
        Dim IndexFields As List(Of String)
        IndexFields = New List(Of String) From {
            "dungeonID"
        }
        Call UpdateDB.CreateIndex(TableName, "IDX_" & TableName & "_DID", IndexFields)

        ' See if we only want to build the table and indexes
        If Not Params.InsertRecords Then
            Exit Sub
        End If

        ' Start processing
        Call InitGridRow(Params.RowLocation)
        Dim TotalRecords As Long = Records.Count

        ' Process Data
        For Each DataField In Records
            DataFields = New List(Of DBField)

            If CancelImport Then Exit Sub

            With DataField.Value
                ' Build the insert list
                DataFields.Add(UpdateDB.BuildDatabaseField("dungeonID", DataField.Key, FieldType.int_type))
                DataFields.Add(UpdateDB.BuildDatabaseField("description", GetTranslation(.description, Params.ImportLanguageCode), FieldType.nvarchar_type))
                DataFields.Add(UpdateDB.BuildDatabaseField("name", GetTranslation(.name, Params.ImportLanguageCode), FieldType.nvarchar_type))
                DataFields.Add(UpdateDB.BuildDatabaseField("archetypeID", .archetypeID, FieldType.int_type))
                DataFields.Add(UpdateDB.BuildDatabaseField("factionID", .factionID, FieldType.int_type))
                DataFields.Add(UpdateDB.BuildDatabaseField("gameplayDescription", GetTranslation(.gameplayDescription, Params.ImportLanguageCode), FieldType.nvarchar_type))

                For Each ShipID In .allowedShipList
                    Dim AllowedShipFields As New List(Of DBField)
                    AllowedShipFields.Add(UpdateDB.BuildDatabaseField("dungeonID", DataField.Key, FieldType.int_type))
                    AllowedShipFields.Add(UpdateDB.BuildDatabaseField("allowedShipID", ShipID, FieldType.int_type))
                    Call UpdateDB.InsertRecord("dungeonsAllowedShipsIDs", UpdateDB.BuildOrderedRecord("dungeonsAllowedShipsIDs", AllowedShipFields))
                Next
            End With

            Call UpdateDB.InsertRecord(TableName, UpdateDB.BuildOrderedRecord(TableName, DataFields))

            ' Update grid progress
            Call UpdateGridRowProgress(Params.RowLocation, Count, TotalRecords)
            Count += 1

        Next

        Call FinalizeGridRow(Params.RowLocation)

    End Sub
End Class

Public Class dungeon
    Public Property _key As Long
    Public Property allowedShipList As List(Of Integer)
    Public Property archetypeID As Integer
    Public Property description As TranslatedNameField
    Public Property factionID As Integer
    Public Property gameplayDescription As TranslatedNameField
    Public Property name As TranslatedNameField
End Class
