' ================================================================================
' RinocopY.Library.Settings.FileINI
' Copyright (c) 2026 Severino Remus / RinocopY
' Alle Rechte vorbehalten. / All rights reserved.
'
' Diese Datei ist Bestandteil von RinocopY.Library.Settings.FileINI.
' Weitere Informationen befinden sich in der Datei LICENSE.md.
'
' This file is part of RinocopY.Library.Settings.FileINI.
' For more information, see the LICENSE.md file.
' ================================================================================

Public Class TestApp

    Private _Settings_ As System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, Object))) = Nothing

    Private Sub TestApp_Load(sender As Object, e As System.EventArgs) Handles MyBase.Load

        cboValueKind.SelectedIndex = 0

        txtFilePath.Text = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "RinocopY.FileINI.Test.ini")

        txtKeyPath.Text = "\Test1\Test2"

        txtValueName.Text = "DemoValue"

        txtValueData.Text = "DemoData"

        txtEncryptedValueName.Text = "EncryptedData"

        txtEncryptionKey.Text = "RinocopY"

        lstCategory.SelectedIndex = 0

        lblStatus.Text = "Bereit"

    End Sub

    Private Sub lstCategory_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles lstCategory.SelectedIndexChanged

        lstFunction.Items.Clear()

        Select Case lstCategory.Text

            Case "FileINI"

                lstFunction.Items.Add("FileINI.Create")

                lstFunction.Items.Add("FileINI.Exists")

                lstFunction.Items.Add("FileINI.Clear")

                lstFunction.Items.Add("FileINI.Load")

                lstFunction.Items.Add("FileINI.Save")

                lstFunction.Items.Add("FileINI.SaveEncrypted")

                lstFunction.Items.Add("FileINI.LoadEncrypted")

                lstFunction.Items.Add("FileINI.Encrypt")

                lstFunction.Items.Add("FileINI.Decrypt")

                lstFunction.Items.Add("FileINI.Delete")

            Case "Key"

                lstFunction.Items.Add("Key.Create")

                lstFunction.Items.Add("Key.Exists")

                lstFunction.Items.Add("Key.GetSubKeyNames")

                lstFunction.Items.Add("Key.GetSubKeyCount")

                lstFunction.Items.Add("Key.Delete")

                lstFunction.Items.Add("Key.DeleteTree")

            Case "Value"

                lstFunction.Items.Add("Value.Set")

                lstFunction.Items.Add("Value.Get")

                lstFunction.Items.Add("Value.GetValueKind")

                lstFunction.Items.Add("Value.Exists")

                lstFunction.Items.Add("Value.GetValueNames")

                lstFunction.Items.Add("Value.GetValueCount")

                lstFunction.Items.Add("Value.Delete")

        End Select

        If lstFunction.Items.Count > 0 = True Then

            lstFunction.SelectedIndex = 0

        End If

    End Sub

    Private Sub btnRun_Click(sender As Object, e As System.EventArgs) Handles btnRun.Click

        Dim _LineBreak_ As String = System.Environment.NewLine

        Dim _DisplayValue_ As Object = Nothing

        Dim _FilePath_ As String = txtFilePath.Text

        Dim _KeyPath_ As String = txtKeyPath.Text

        Dim _ValueName_ As String = txtValueName.Text

        Dim _ValueData_ As Object = txtValueData.Text

        Dim _EncryptedValueName_ As String = txtEncryptedValueName.Text

        Dim _EncryptionKey_ As String = txtEncryptionKey.Text

        Dim _ValueKind_ As Global.RinocopY.Library.Settings.FileINI.ValueKind = Global.RinocopY.Library.Settings.FileINI.ValueKind.String

        txtOutput.Clear()

        lblStatus.Text = "Läuft"

        txtOutput.AppendText("RinocopY.Library.Settings.FileINI" & _LineBreak_)

        txtOutput.AppendText("============================================================" & _LineBreak_)

        txtOutput.AppendText("Funktion: " & lstFunction.Text & _LineBreak_)

        txtOutput.AppendText(_LineBreak_)

        txtOutput.AppendText("Operation:" & _LineBreak_)

        Try

            If cboValueKind.Text = "ExpandString" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.FileINI.ValueKind.ExpandString

            End If

            If cboValueKind.Text = "Binary" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.FileINI.ValueKind.Binary

                _ValueData_ = System.Text.Encoding.UTF8.GetBytes(txtValueData.Text)

            End If

            If cboValueKind.Text = "DWord" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.FileINI.ValueKind.DWord

                _ValueData_ = System.Int32.Parse(txtValueData.Text)

            End If

            If cboValueKind.Text = "MultiString" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.FileINI.ValueKind.MultiString

                _ValueData_ = txtValueData.Text.Split("|"c)

            End If

            If cboValueKind.Text = "QWord" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.FileINI.ValueKind.QWord

                _ValueData_ = System.Int64.Parse(txtValueData.Text)

            End If

            Select Case lstFunction.Text

                Case "FileINI.Create"

                    txtOutput.AppendText("FileINI.Create(): " & Global.RinocopY.Library.Settings.FileINI.Create(_FilePath_).ToString() & _LineBreak_)

                Case "FileINI.Exists"

                    txtOutput.AppendText("FileINI.Exists(): " & Global.RinocopY.Library.Settings.FileINI.Exists(_FilePath_).ToString() & _LineBreak_)

                Case "FileINI.Clear"

                    txtOutput.AppendText("FileINI.Clear(): " & Global.RinocopY.Library.Settings.FileINI.Clear(_FilePath_).ToString() & _LineBreak_)

                Case "FileINI.Load"

                    _Settings_ = Global.RinocopY.Library.Settings.FileINI.Load(_FilePath_)

                    txtOutput.AppendText("FileINI.Load(): " & If(_Settings_ Is Nothing = True, "Nothing", _Settings_.Count.ToString() & " Schlüssel") & _LineBreak_)

                    If _Settings_ Is Nothing = False Then

                        txtOutput.AppendText("FileINI Inhalt:" & _LineBreak_)

                        Dim _DictionaryKeyPaths_ As New System.Collections.Generic.List(Of String)(_Settings_.Keys)

                        _DictionaryKeyPaths_.Sort(System.StringComparer.OrdinalIgnoreCase)

                        For Each _DictionaryKeyPath_ As String In _DictionaryKeyPaths_

                            txtOutput.AppendText("[" & _DictionaryKeyPath_ & "]" & _LineBreak_)

                            If _Settings_(_DictionaryKeyPath_).Count = 0 = True Then

                                txtOutput.AppendText("  <Keine Werte>" & _LineBreak_)

                            End If

                            Dim _DictionaryValueNames_ As New System.Collections.Generic.List(Of String)(_Settings_(_DictionaryKeyPath_).Keys)

                            _DictionaryValueNames_.Sort(System.StringComparer.OrdinalIgnoreCase)

                            For Each _DictionaryValueName_ As String In _DictionaryValueNames_

                                Dim _ValueRecord_ As System.Collections.Generic.Dictionary(Of String, Object) = _Settings_(_DictionaryKeyPath_)(_DictionaryValueName_)

                                Dim _DisplayType_ As String = "Nothing"

                                Dim _DisplayData_ As String = "Nothing"

                                If _ValueRecord_ Is Nothing = False Then

                                    If _ValueRecord_.ContainsKey("Type") = True Then

                                        _DisplayValue_ = _ValueRecord_("Type")

                                        _DisplayType_ = If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_)))

                                    End If

                                    If _ValueRecord_.ContainsKey("Data") = True Then

                                        _DisplayValue_ = _ValueRecord_("Data")

                                        Dim _ValueDataHandled_ As Boolean = False

                                        If _DisplayValue_ Is Nothing = True Then

                                            _DisplayData_ = "Nothing"

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is Byte() = True Then

                                            _DisplayData_ = System.BitConverter.ToString(CType(_DisplayValue_, Byte()))

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is String() = True Then

                                            _DisplayData_ = String.Join("|", CType(_DisplayValue_, String()))

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is String = True Then

                                            If CType(_DisplayValue_, String) = String.Empty = True Then

                                                _DisplayData_ = Chr(34) & Chr(34)

                                            Else

                                                _DisplayData_ = CType(_DisplayValue_, String)

                                            End If

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False Then

                                            _DisplayData_ = System.Convert.ToString(_DisplayValue_)

                                        End If

                                    End If

                                End If

                                txtOutput.AppendText("  " & _DictionaryValueName_ & _LineBreak_)

                                txtOutput.AppendText("    Type: " & _DisplayType_ & _LineBreak_)

                                txtOutput.AppendText("    Data: " & _DisplayData_ & _LineBreak_)

                            Next

                        Next

                    End If

                Case "FileINI.Save"

                    If _Settings_ Is Nothing = True Then

                        _Settings_ = New System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, Object)))(System.StringComparer.OrdinalIgnoreCase)

                    End If

                    txtOutput.AppendText("FileINI.Save(): " & Global.RinocopY.Library.Settings.FileINI.Save(_FilePath_, _Settings_).ToString() & _LineBreak_)

                Case "FileINI.SaveEncrypted"

                    If _Settings_ Is Nothing = True Then

                        _Settings_ = New System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, Object)))(System.StringComparer.OrdinalIgnoreCase)

                    End If

                    txtOutput.AppendText("FileINI.SaveEncrypted(): " & Global.RinocopY.Library.Settings.FileINI.SaveEncrypted(_FilePath_, _Settings_, _EncryptedValueName_, _EncryptionKey_).ToString() & _LineBreak_)

                Case "FileINI.LoadEncrypted"

                    _Settings_ = Global.RinocopY.Library.Settings.FileINI.LoadEncrypted(_FilePath_, _EncryptedValueName_, _EncryptionKey_)

                    txtOutput.AppendText("FileINI.LoadEncrypted(): " & If(_Settings_ Is Nothing = True, "Nothing", _Settings_.Count.ToString() & " Schlüssel") & _LineBreak_)

                    If _Settings_ Is Nothing = False Then

                        txtOutput.AppendText("FileINI verschlüsselt Inhalt:" & _LineBreak_)

                        Dim _DictionaryKeyPaths_ As New System.Collections.Generic.List(Of String)(_Settings_.Keys)

                        _DictionaryKeyPaths_.Sort(System.StringComparer.OrdinalIgnoreCase)

                        For Each _DictionaryKeyPath_ As String In _DictionaryKeyPaths_

                            txtOutput.AppendText("[" & _DictionaryKeyPath_ & "]" & _LineBreak_)

                            If _Settings_(_DictionaryKeyPath_).Count = 0 = True Then

                                txtOutput.AppendText("  <Keine Werte>" & _LineBreak_)

                            End If

                            Dim _DictionaryValueNames_ As New System.Collections.Generic.List(Of String)(_Settings_(_DictionaryKeyPath_).Keys)

                            _DictionaryValueNames_.Sort(System.StringComparer.OrdinalIgnoreCase)

                            For Each _DictionaryValueName_ As String In _DictionaryValueNames_

                                Dim _ValueRecord_ As System.Collections.Generic.Dictionary(Of String, Object) = _Settings_(_DictionaryKeyPath_)(_DictionaryValueName_)

                                Dim _DisplayType_ As String = "Nothing"

                                Dim _DisplayData_ As String = "Nothing"

                                If _ValueRecord_ Is Nothing = False Then

                                    If _ValueRecord_.ContainsKey("Type") = True Then

                                        _DisplayValue_ = _ValueRecord_("Type")

                                        _DisplayType_ = If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_)))

                                    End If

                                    If _ValueRecord_.ContainsKey("Data") = True Then

                                        _DisplayValue_ = _ValueRecord_("Data")

                                        Dim _ValueDataHandled_ As Boolean = False

                                        If _DisplayValue_ Is Nothing = True Then

                                            _DisplayData_ = "Nothing"

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is Byte() = True Then

                                            _DisplayData_ = System.BitConverter.ToString(CType(_DisplayValue_, Byte()))

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is String() = True Then

                                            _DisplayData_ = String.Join("|", CType(_DisplayValue_, String()))

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is String = True Then

                                            If CType(_DisplayValue_, String) = String.Empty = True Then

                                                _DisplayData_ = Chr(34) & Chr(34)

                                            Else

                                                _DisplayData_ = CType(_DisplayValue_, String)

                                            End If

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False Then

                                            _DisplayData_ = System.Convert.ToString(_DisplayValue_)

                                        End If

                                    End If

                                End If

                                txtOutput.AppendText("  " & _DictionaryValueName_ & _LineBreak_)

                                txtOutput.AppendText("    Type: " & _DisplayType_ & _LineBreak_)

                                txtOutput.AppendText("    Data: " & _DisplayData_ & _LineBreak_)

                            Next

                        Next

                    End If

                Case "FileINI.Encrypt"

                    txtOutput.AppendText("FileINI.Encrypt(): " & Global.RinocopY.Library.Settings.FileINI.Encrypt(_FilePath_, _EncryptedValueName_, _EncryptionKey_).ToString() & _LineBreak_)

                Case "FileINI.Decrypt"

                    txtOutput.AppendText("FileINI.Decrypt(): " & Global.RinocopY.Library.Settings.FileINI.Decrypt(_FilePath_, _EncryptedValueName_, _EncryptionKey_).ToString() & _LineBreak_)

                Case "FileINI.Delete"

                    txtOutput.AppendText("FileINI.Delete(): " & Global.RinocopY.Library.Settings.FileINI.Delete(_FilePath_).ToString() & _LineBreak_)

                Case "Key.Create"

                    txtOutput.AppendText("Key.Create(): " & Global.RinocopY.Library.Settings.FileINI.Key.Create(_FilePath_, _KeyPath_).ToString() & _LineBreak_)

                Case "Key.Exists"

                    txtOutput.AppendText("Key.Exists(): " & Global.RinocopY.Library.Settings.FileINI.Key.Exists(_FilePath_, _KeyPath_).ToString() & _LineBreak_)

                Case "Key.GetSubKeyNames"

                    Dim _SubKeyNames_ As System.Collections.Generic.List(Of String) = Global.RinocopY.Library.Settings.FileINI.Key.GetSubKeyNames(_FilePath_, _KeyPath_)

                    If _SubKeyNames_ Is Nothing = True Then

                        txtOutput.AppendText("Key.GetSubKeyNames(): Nothing" & _LineBreak_)

                    Else

                        txtOutput.AppendText("Key.GetSubKeyNames():" & _LineBreak_)

                        For Each _Name_ As String In _SubKeyNames_

                            _DisplayValue_ = _Name_

                            txtOutput.AppendText("- " & If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_))) & _LineBreak_)

                        Next

                    End If

                Case "Key.GetSubKeyCount"

                    Dim _SubKeyCount_ As Integer? = Global.RinocopY.Library.Settings.FileINI.Key.GetSubKeyCount(_FilePath_, _KeyPath_)

                    txtOutput.AppendText("Key.GetSubKeyCount(): " & If(_SubKeyCount_.HasValue = True, _SubKeyCount_.Value.ToString(), "Nothing") & _LineBreak_)

                Case "Key.Delete"

                    txtOutput.AppendText("Key.Delete(): " & Global.RinocopY.Library.Settings.FileINI.Key.Delete(_FilePath_, _KeyPath_).ToString() & _LineBreak_)

                Case "Key.DeleteTree"

                    txtOutput.AppendText("Key.DeleteTree(): " & Global.RinocopY.Library.Settings.FileINI.Key.DeleteTree(_FilePath_, _KeyPath_).ToString() & _LineBreak_)

                Case "Value.Set"

                    txtOutput.AppendText("Value.Set(): " & Global.RinocopY.Library.Settings.FileINI.Value.Set(_FilePath_, _KeyPath_, _ValueName_, _ValueData_, _ValueKind_).ToString() & _LineBreak_)

                Case "Value.Get"

                    _DisplayValue_ = Global.RinocopY.Library.Settings.FileINI.Value.Get(_FilePath_, _KeyPath_, _ValueName_)

                    txtOutput.AppendText("Value.Get(): " & If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_))) & _LineBreak_)

                Case "Value.GetValueKind"

                    Dim _CurrentValueKind_ As Global.RinocopY.Library.Settings.FileINI.ValueKind? = Global.RinocopY.Library.Settings.FileINI.Value.GetValueKind(_FilePath_, _KeyPath_, _ValueName_)

                    txtOutput.AppendText("Value.GetValueKind(): " & If(_CurrentValueKind_.HasValue = True, _CurrentValueKind_.Value.ToString(), "Nothing") & _LineBreak_)

                Case "Value.Exists"

                    txtOutput.AppendText("Value.Exists(): " & Global.RinocopY.Library.Settings.FileINI.Value.Exists(_FilePath_, _KeyPath_, _ValueName_).ToString() & _LineBreak_)

                Case "Value.GetValueNames"

                    Dim _ValueNames_ As System.Collections.Generic.List(Of String) = Global.RinocopY.Library.Settings.FileINI.Value.GetValueNames(_FilePath_, _KeyPath_)

                    If _ValueNames_ Is Nothing = True Then

                        txtOutput.AppendText("Value.GetValueNames(): Nothing" & _LineBreak_)

                    Else

                        txtOutput.AppendText("Value.GetValueNames():" & _LineBreak_)

                        For Each _Name_ As String In _ValueNames_

                            _DisplayValue_ = _Name_

                            txtOutput.AppendText("- " & If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_))) & _LineBreak_)

                        Next

                    End If

                Case "Value.GetValueCount"

                    Dim _ValueCount_ As Integer? = Global.RinocopY.Library.Settings.FileINI.Value.GetValueCount(_FilePath_, _KeyPath_)

                    txtOutput.AppendText("Value.GetValueCount(): " & If(_ValueCount_.HasValue = True, _ValueCount_.Value.ToString(), "Nothing") & _LineBreak_)

                Case "Value.Delete"

                    txtOutput.AppendText("Value.Delete(): " & Global.RinocopY.Library.Settings.FileINI.Value.Delete(_FilePath_, _KeyPath_, _ValueName_).ToString() & _LineBreak_)

            End Select

            lblStatus.Text = "Fertig"

        Catch _Exception_ As System.Exception

            lblStatus.Text = "Fehler"

            txtOutput.AppendText("Fehler: " & _Exception_.GetType().FullName & _LineBreak_)

            txtOutput.AppendText(_Exception_.Message & _LineBreak_)

        End Try

    End Sub

    Private Sub btnClearOutput_Click(sender As Object, e As System.EventArgs) Handles btnClearOutput.Click

        txtOutput.Clear()

        lblStatus.Text = "Bereit"

    End Sub

End Class