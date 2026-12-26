Public Class graphicMaterialSets
    Inherits SDEFilesBase
    Implements IImporter(Of graphicMaterialSet)
    Implements IDatabaseImporter(Of graphicMaterialSet)

    Public Const BaseFileName As String = "graphicMaterialSets"

    Public Sub New(ByVal FileName As String, ByVal FilePath As String, ImportDatabase As Object)
        MyBase.New(FileName, FilePath, ImportDatabase)
    End Sub

    ''' <summary>
    ''' Imports the sde file into the database set in the constructor
    ''' </summary>
    Public Function ImportFile() As Dictionary(Of Long, graphicMaterialSet) Implements IImporter(Of graphicMaterialSet).ImportFile

        FileNameErrorTracker = BaseFileName

        Return ImportJSONlFile(Of graphicMaterialSet)(SDEFilePath, Function(c) c._key)

    End Function

    ''' <summary>
    ''' Imports the SDE file into the database set in the constructor
    ''' </summary>
    ''' <param name="Params">What the row location is and whether to insert the data or not (for bulk import)</param>
    Public Sub InsertDatatoDatabase(Records As Dictionary(Of Long, graphicMaterialSet), ByVal Params As ImportParameters) _
        Implements IDatabaseImporter(Of graphicMaterialSet).InsertDatatoDatabase
        FileNameErrorTracker = BaseFileName
        If Records.Count = 0 And Params.InsertRecords Then Exit Sub

        Dim DataFields As List(Of DBField)
        Dim Count As Long = 0

        ' Build table
        Dim Table As New List(Of DBTableField) From {
            New DBTableField("graphicMaterialSetID", FieldType.int_type, 0, True),
            New DBTableField("colorHull", FieldType.varchar_type, 100, True),
            New DBTableField("colorPrimary", FieldType.double_type, 100, True),
            New DBTableField("colorSecondary", FieldType.double_type, 100, True),
            New DBTableField("colorWindow", FieldType.double_type, 100, True)
        }

        Call UpdateDB.CreateTable(TableName, Table)

        ' Create indexes
        Dim IndexFields As List(Of String)
        IndexFields = New List(Of String) From {
            "characterTitleID"
        }
        Call UpdateDB.CreateIndex(TableName, "IDX_" & TableName & "_CTID", IndexFields)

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
                DataFields.Add(UpdateDB.BuildDatabaseField("graphicMaterialSetID", DataField.Key, FieldType.int_type))
                DataFields.Add(UpdateDB.BuildDatabaseField("name", .custommaterial1, FieldType.nvarchar_type))
            End With

            Call UpdateDB.InsertRecord(TableName, UpdateDB.BuildOrderedRecord(TableName, DataFields))

            ' Update grid progress
            Call UpdateGridRowProgress(Params.RowLocation, Count, TotalRecords)
            Count += 1

        Next

        Call FinalizeGridRow(Params.RowLocation)

    End Sub
End Class

Public Class graphicMaterialSet
    Public Property _key As Long
    Public Property colorHull As abgr
    Public Property colorPrimary As abgr
    Public Property colorSecondary As abgr
    Public Property colorWindow As abgr
    Public Property custommaterial1 As String
    Public Property custommaterial2 As String
    Public Property description As String
    Public Property material1 As String
    Public Property material2 As String
    Public Property material3 As String
    Public Property material4 As String
    Public Property resPathInsert As String
    Public Property sofFactionName As String
    Public Property sofPatternName As String
    Public Property sofRaceHint As String

End Class
