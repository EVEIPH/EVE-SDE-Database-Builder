Public Class typeLists
    Inherits SDEFilesBase
    Implements IImporter(Of typeList)
    Implements IDatabaseImporter(Of typeList)

    Public Const BaseFileName As String = "typeLists"

    Public Sub New(ByVal FileName As String, ByVal FilePath As String, ImportDatabase As Object)
        MyBase.New(FileName, FilePath, ImportDatabase)
    End Sub

    ''' <summary>
    ''' Imports the sde file into the database set in the constructor
    ''' </summary>
    Public Function ImportFile() As Dictionary(Of Long, typeList) Implements IImporter(Of typeList).ImportFile

        FileNameErrorTracker = BaseFileName

        Return ImportJSONlFile(Of typeList)(SDEFilePath, Function(c) c._key)

    End Function

    ''' <summary>
    ''' Imports the SDE file into the database set in the constructor
    ''' </summary>
    ''' <param name="Params">What the row location is and whether to insert the data or not (for bulk import)</param>
    Public Sub InsertDatatoDatabase(Records As Dictionary(Of Long, typeList), ByVal Params As ImportParameters) _
        Implements IDatabaseImporter(Of typeList).InsertDatatoDatabase
        FileNameErrorTracker = BaseFileName
        If Records.Count = 0 And Params.InsertRecords Then Exit Sub

        Dim DataFields As List(Of DBField)
        Dim Count As Long = 0

        ' Build table
        Dim Table As New List(Of DBTableField) From {
            New DBTableField("typeListID", FieldType.int_type, 0, True),
            New DBTableField("displayDescription", FieldType.text_type, MaxFieldLen, True),
            New DBTableField("displayName", FieldType.varchar_type, 100, True),
            New DBTableField("name", FieldType.varchar_type, 100, True)
        }

        Call UpdateDB.CreateTable(TableName, Table)

        Table = New List(Of DBTableField) From {
            New DBTableField("typeListID", FieldType.int_type, 0, True),
            New DBTableField("excludedCategoryID", FieldType.int_type, 0, True)
        }

        Call UpdateDB.CreateTable("typeListsExcludedCategoryIDs", Table)

        Table = New List(Of DBTableField) From {
            New DBTableField("typeListID", FieldType.int_type, 0, True),
            New DBTableField("excludedGroupID", FieldType.int_type, 0, True)
        }

        Call UpdateDB.CreateTable("typeListsExcludedGroupIDs", Table)

        Table = New List(Of DBTableField) From {
            New DBTableField("typeListID", FieldType.int_type, 0, True),
            New DBTableField("excludedTypeID", FieldType.int_type, 0, True)
        }

        Call UpdateDB.CreateTable("typeListsExcludedTypeIDs", Table)

        Table = New List(Of DBTableField) From {
            New DBTableField("typeListID", FieldType.int_type, 0, True),
            New DBTableField("includedCategoryID", FieldType.int_type, 0, True)
        }

        Call UpdateDB.CreateTable("typeListsIncludedCategoryIDs", Table)

        Table = New List(Of DBTableField) From {
            New DBTableField("typeListID", FieldType.int_type, 0, True),
            New DBTableField("includedGroupID", FieldType.int_type, 0, True)
        }

        Call UpdateDB.CreateTable("typeListsIncludedGroupIDs", Table)

        Table = New List(Of DBTableField) From {
            New DBTableField("typeListID", FieldType.int_type, 0, True),
            New DBTableField("includedTypeID", FieldType.int_type, 0, True)
        }

        Call UpdateDB.CreateTable("typeListsIncludedTypeIDs", Table)

        ' Create indexes
        Dim IndexFields As List(Of String)
        IndexFields = New List(Of String) From {
            "typeListID"
        }
        Call UpdateDB.CreateIndex(TableName, "IDX_" & TableName & "_TLID", IndexFields)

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
                DataFields.Add(UpdateDB.BuildDatabaseField("typeListID", DataField.Key, FieldType.int_type))
                DataFields.Add(UpdateDB.BuildDatabaseField("displayDescription", GetTranslation(.displayDescription, Params.ImportLanguageCode), FieldType.nvarchar_type))
                DataFields.Add(UpdateDB.BuildDatabaseField("displayName", GetTranslation(.displayName, Params.ImportLanguageCode), FieldType.nvarchar_type))
                DataFields.Add(UpdateDB.BuildDatabaseField("name", .name, FieldType.nvarchar_type))
            End With

            Call UpdateDB.InsertRecord(TableName, UpdateDB.BuildOrderedRecord(TableName, DataFields))

            For Each ExcludedCategoryID In DataField.Value.excludedCategoryIDs
                Dim ExcludedCategoryFields As New List(Of DBField)
                ExcludedCategoryFields.Add(UpdateDB.BuildDatabaseField("typeListID", DataField.Key, FieldType.int_type))
                ExcludedCategoryFields.Add(UpdateDB.BuildDatabaseField("excludedCategoryID", ExcludedCategoryID, FieldType.int_type))
                Call UpdateDB.InsertRecord("typeListsExcludedCategoryIDs", UpdateDB.BuildOrderedRecord("typeListsExcludedCategoryIDs", ExcludedCategoryFields))
            Next

            For Each ExcludedGroupID In DataField.Value.excludedGroupIDs
                Dim ExcludedGroupFields As New List(Of DBField)
                ExcludedGroupFields.Add(UpdateDB.BuildDatabaseField("typeListID", DataField.Key, FieldType.int_type))
                ExcludedGroupFields.Add(UpdateDB.BuildDatabaseField("excludedGroupID", ExcludedGroupID, FieldType.int_type))
                Call UpdateDB.InsertRecord("typeListsExcludedGroupIDs", UpdateDB.BuildOrderedRecord("typeListsExcludedGroupIDs", ExcludedGroupFields))
            Next

            For Each ExcludedTypeID In DataField.Value.excludedTypeIDs
                Dim ExcludedTypeFields As New List(Of DBField)
                ExcludedTypeFields.Add(UpdateDB.BuildDatabaseField("typeListID", DataField.Key, FieldType.int_type))
                ExcludedTypeFields.Add(UpdateDB.BuildDatabaseField("excludedTypeID", ExcludedTypeID, FieldType.int_type))
                Call UpdateDB.InsertRecord("typeListsExcludedTypeIDs", UpdateDB.BuildOrderedRecord("typeListsExcludedTypeIDs", ExcludedTypeFields))
            Next

            For Each IncludedCategoryID In DataField.Value.includedCategoryIDs
                Dim IncludedCategoryFields As New List(Of DBField)
                IncludedCategoryFields.Add(UpdateDB.BuildDatabaseField("typeListID", DataField.Key, FieldType.int_type))
                IncludedCategoryFields.Add(UpdateDB.BuildDatabaseField("includedCategoryID", IncludedCategoryID, FieldType.int_type))
                Call UpdateDB.InsertRecord("typeListsIncludedCategoryIDs", UpdateDB.BuildOrderedRecord("typeListsIncludedCategoryIDs", IncludedCategoryFields))
            Next

            For Each IncludedGroupID In DataField.Value.includedGroupIDs
                Dim IncludedGroupFields As New List(Of DBField)
                IncludedGroupFields.Add(UpdateDB.BuildDatabaseField("typeListID", DataField.Key, FieldType.int_type))
                IncludedGroupFields.Add(UpdateDB.BuildDatabaseField("includedGroupID", IncludedGroupID, FieldType.int_type))
                Call UpdateDB.InsertRecord("typeListsIncludedGroupIDs", UpdateDB.BuildOrderedRecord("typeListsIncludedGroupIDs", IncludedGroupFields))
            Next

            For Each IncludedTypeID In DataField.Value.includedTypeIDs
                Dim IncludedTypeFields As New List(Of DBField)
                IncludedTypeFields.Add(UpdateDB.BuildDatabaseField("typeListID", DataField.Key, FieldType.int_type))
                IncludedTypeFields.Add(UpdateDB.BuildDatabaseField("includedTypeID", IncludedTypeID, FieldType.int_type))
                Call UpdateDB.InsertRecord("typeListsIncludedTypeIDs", UpdateDB.BuildOrderedRecord("typeListsIncludedTypeIDs", IncludedTypeFields))
            Next

            ' Update grid progress
            Call UpdateGridRowProgress(Params.RowLocation, Count, TotalRecords)
            Count += 1

        Next

        Call FinalizeGridRow(Params.RowLocation)

    End Sub
End Class

Public Class typeList
    Public Property _key As Long
    Public Property displayDescription As TranslatedNameField
    Public Property displayName As TranslatedNameField
    Public Property name As String
    Public Property excludedCategoryIDs As List(Of Integer)
    Public Property excludedGroupIDs As List(Of Integer)
    Public Property excludedTypeIDs As List(Of Integer)
    Public Property includedCategoryIDs As List(Of Integer)
    Public Property includedGroupIDs As List(Of Integer)
    Public Property includedTypeIDs As List(Of Integer)
End Class
