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

' Öffnet die technische Partial-Hülle FileINI, damit die zugehörigen Library-Bereiche auf mehrere Dateien verteilt bleiben können.
Partial Public Class FileINI

    ''' <summary>
    ''' Bündelt Funktionen zum Verwalten von Werten im jeweiligen Settings-Speicher.
    ''' </summary>
    Partial Public Class Value

        ''' <summary>
        ''' Schreibt oder aktualisiert einen Wert mit Nutzdaten und Wertart im angegebenen Schlüsselpfad.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <param name="_INIValueName_">Der Name des INI-Werts, der gelesen, geschrieben, geprüft oder gelöscht werden soll.</param>
        ''' <param name="_INIValueData_">Die Nutzdaten, die im INI-Wert gespeichert werden sollen.</param>
        ''' <param name="_INIValueKind_">Die Wertart, mit der der INI-Wert gespeichert werden soll.</param>
        ''' <returns>Ein Ergebniswert aus FileINI.Value.Result.Set, der das Schreiben eines Werts als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
        Public Shared Function [Set](_FilePath_ As String, _INIKeyPath_ As String, _INIValueName_ As String, _INIValueData_ As Object, _INIValueKind_ As FileINI.ValueKind) As FileINI.Value.Result.Set

            ' Sichert das Schreiben des INI-Werts ab, damit Set.Error bei unerwarteten Strukturfehlern zurückgegeben wird.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                    Return FileINI.Value.Result.Set.InvalidFilePath

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _INIKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return FileINI.Value.Result.Set.InvalidKeyPath

                End If

                ' Bricht ab, wenn kein Wertname übergeben wurde, weil der Settings-Wert sonst nicht eindeutig adressiert werden kann.
                If _INIValueName_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Wertnamen, damit der Aufrufer fehlerhafte Wertbezeichner gezielt korrigieren kann.
                    Return FileINI.Value.Result.Set.InvalidValueName

                End If

                ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
                Dim _CleanFilePath_ As String = System.IO.Path.GetFullPath(_FilePath_.Trim())

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _INIKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt eine fehlende Datei, damit der Lesevorgang einen definierten Leer- oder Fehlerfall behandeln kann.
                If System.IO.File.Exists(_CleanFilePath_) = False Then

                    ' Meldet eine fehlende Datei, weil der angeforderte Speicherinhalt nicht gelesen werden kann.
                    Return FileINI.Value.Result.Set.FileNotFound

                End If

                ' Prüft das ReadOnly-Attribut der Datei, damit ein schreibgeschützter Speicherort nicht verändert wird.
                If (System.IO.File.GetAttributes(_CleanFilePath_) And System.IO.FileAttributes.ReadOnly) = System.IO.FileAttributes.ReadOnly Then

                    ' Meldet einen schreibgeschützten Speicherort, weil die Datei nicht sicher geändert werden darf.
                    Return FileINI.Value.Result.Set.ReadOnly

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet ReadError für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                    Return FileINI.Value.Result.Set.ReadError

                End If

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet KeyNotFound für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                    Return FileINI.Value.Result.Set.KeyNotFound

                End If

                ' Erstellt den Wertdatensatz mit Wertinhalt und Wertart, damit Wertinhalt und Werttyp gemeinsam gespeichert werden.
                Dim _ValueDictionary_ As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)

                ' Ordnet die angegebene Wertart der gespeicherten Typbezeichnung zu, damit Wertinhalt und Wertart im Settings-Modell zusammenpassen.
                Select Case _INIValueKind_

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case FileINI.ValueKind.String, FileINI.ValueKind.ExpandString

                        ' Prüft, ob dem INI-Werteintrag der Dateninhalt fehlt, damit ein unvollständiger Datensatz nicht übernommen wird.
                        If _INIValueData_ Is Nothing = True Then

                            ' Meldet InvalidValueData für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                            Return FileINI.Value.Result.Set.InvalidValueData

                        End If

                        ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                        _ValueDictionary_("Data") = CStr(_INIValueData_)

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case FileINI.ValueKind.DWord

                        ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                        _ValueDictionary_("Data") = CInt(_INIValueData_)

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case FileINI.ValueKind.QWord

                        ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                        _ValueDictionary_("Data") = CLng(_INIValueData_)

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case FileINI.ValueKind.Binary

                        ' Wandelt den Wertinhalt in ein Bytearray um, damit Binärdaten bytegenau gespeichert werden können.
                        Dim _Bytes_ As Byte() = TryCast(_INIValueData_, Byte())

                        ' Prüft, ob der Bytes fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
                        If _Bytes_ Is Nothing = True Then

                            ' Meldet InvalidValueData für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                            Return FileINI.Value.Result.Set.InvalidValueData

                        End If

                        ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                        _ValueDictionary_("Data") = _Bytes_

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case FileINI.ValueKind.MultiString

                        ' Wandelt den Wertinhalt in eine Zeichenkettenliste um, damit MultiString-Daten zeilengetreu gespeichert werden können.
                        Dim _Strings_ As String() = TryCast(_INIValueData_, String())

                        ' Prüft, ob der Strings fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
                        If _Strings_ Is Nothing = True Then

                            ' Meldet InvalidValueData für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                            Return FileINI.Value.Result.Set.InvalidValueData

                        End If

                        ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                        _ValueDictionary_("Data") = _Strings_

                    ' Behandelt den Wert Else, damit dieser Fall in Set eindeutig abgebildet wird.
                    Case Else

                        ' Meldet eine ungültige Wertart, weil die Nutzdaten sonst nicht typgerecht gespeichert oder gelesen werden können.
                        Return FileINI.Value.Result.Set.InvalidValueKind

                End Select

                ' Speichert die Wertart als Text, damit der Wert später typgerecht rekonstruiert werden kann.
                _ValueDictionary_("Type") = _INIValueKind_.ToString()

                ' Speichert den vorbereiteten Wertdatensatz im angegebenen Settings-Schlüssel.
                _Settings_(_CleanKeyPath_)(_INIValueName_) = _ValueDictionary_

                ' Wertet den Speichervorgang aus, damit nur ein tatsächlich geschriebener Settings-Zustand als Erfolg gemeldet wird.
                If FileINI.Save(_CleanFilePath_, _Settings_) = FileINI.Result.Save.Success Then

                    ' Meldet den erfolgreichen Abschluss beim Schreiben des Werts, damit der Aufrufer der Vorgang als erledigt auswerten kann.
                    Return FileINI.Value.Result.Set.Success

                End If

                ' Meldet WriteError für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Value.Result.Set.WriteError

            ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
            Catch _Exception_ As System.UnauthorizedAccessException

                ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
                Return FileINI.Value.Result.Set.AccessDenied

            ' Meldet Datei- oder Gerätefehler beim Schreiben des Werts über den passenden Fehlercode, damit der Aufrufer Speicherprobleme getrennt behandeln kann.
            Catch _Exception_ As System.IO.IOException

                ' Meldet WriteError für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Value.Result.Set.WriteError

            ' Meldet FileINI.Value.Result.Set.Error, wenn der Wert wegen eines unerwarteten Fehlers nicht gespeichert werden konnte.
            Catch _Exception_ As System.Exception

                ' Meldet FileINI.Value.Result.Set.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
                Return FileINI.Value.Result.Set.Error

            End Try

        End Function

        ''' <summary>
        ''' Liest die Nutzdaten eines Werts aus dem angegebenen Schlüsselpfad.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <param name="_INIValueName_">Der Name des INI-Werts, der gelesen, geschrieben, geprüft oder gelöscht werden soll.</param>
        ''' <returns>Ein Ergebniswert, der das Schreiben des INI-Werts als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
        Public Shared Function [Get](_FilePath_ As String, _INIKeyPath_ As String, _INIValueName_ As String) As Object

            ' Meldet einen nicht lesbaren INI-Wert als Nothing, wenn der Wertinhalt nicht ermittelt werden kann.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True OrElse _INIKeyPath_ Is Nothing = True OrElse _INIValueName_ Is Nothing = True Then

                    ' Meldet einen nicht ermittelbaren Wertinhalt, damit der Aufrufer fehlende oder unlesbare Werte von gültigen Daten unterscheiden kann.
                    Return Nothing

                End If

                ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
                Dim _CleanFilePath_ As String = System.IO.Path.GetFullPath(_FilePath_.Trim())

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _INIKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet einen nicht ermittelbaren Wertinhalt, damit der Aufrufer fehlende oder unlesbare Werte von gültigen Daten unterscheiden kann.
                    Return Nothing

                End If

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet einen nicht ermittelbaren Wertinhalt, damit der Aufrufer fehlende oder unlesbare Werte von gültigen Daten unterscheiden kann.
                    Return Nothing

                End If

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_(_CleanKeyPath_).ContainsKey(_INIValueName_) = False Then

                    ' Meldet einen nicht ermittelbaren Wertinhalt, damit der Aufrufer fehlende oder unlesbare Werte von gültigen Daten unterscheiden kann.
                    Return Nothing

                End If

                ' Gibt den gespeicherten Wertinhalt aus der Settings-Struktur an den Aufrufer zurück.
                Return _Settings_(_CleanKeyPath_)(_INIValueName_)("Data")

            ' Fängt Lesefehler beim Wertzugriff ab, damit ein unlesbarer INI-Wert als Nothing gemeldet wird.
            Catch _Exception_ As System.Exception

                ' Meldet einen nicht ermittelbaren Wertinhalt, damit der Aufrufer fehlende oder unlesbare Werte von gültigen Daten unterscheiden kann.
                Return Nothing

            End Try

        End Function

        ''' <summary>
        ''' Liest die gespeicherte Wertart eines Werts im angegebenen Schlüsselpfad aus.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <param name="_INIValueName_">Der Name des INI-Werts, der gelesen, geschrieben, geprüft oder gelöscht werden soll.</param>
        ''' <returns>Der gespeicherte Wertinhalt oder Nothing, wenn Schlüsselpfad, Wertname oder Wertdaten nicht vorhanden sind.</returns>
        Public Shared Function [GetValueKind](_FilePath_ As String, _INIKeyPath_ As String, _INIValueName_ As String) As FileINI.ValueKind?

            ' Meldet eine nicht lesbare Wertart als Nothing, wenn die Typangabe nicht ermittelt werden kann.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True OrElse _INIKeyPath_ Is Nothing = True OrElse _INIValueName_ Is Nothing = True Then

                    ' Meldet eine nicht ermittelbare Wertart, damit der Aufrufer unvollständige Wertdatensätze erkennen kann.
                    Return Nothing

                End If

                ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
                Dim _CleanFilePath_ As String = System.IO.Path.GetFullPath(_FilePath_.Trim())

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _INIKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet eine nicht ermittelbare Wertart, damit der Aufrufer unvollständige Wertdatensätze erkennen kann.
                    Return Nothing

                End If

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet eine nicht ermittelbare Wertart, damit der Aufrufer unvollständige Wertdatensätze erkennen kann.
                    Return Nothing

                End If

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_(_CleanKeyPath_).ContainsKey(_INIValueName_) = False Then

                    ' Meldet eine nicht ermittelbare Wertart, damit der Aufrufer unvollständige Wertdatensätze erkennen kann.
                    Return Nothing

                End If

                ' Liest den gespeicherten Typtext aus der Settings-Struktur, damit die Wertdaten mit der passenden Datenart verarbeitet werden.
                Dim _TypeText_ As String = CStr(_Settings_(_CleanKeyPath_)(_INIValueName_)("Type"))

                ' Gibt die Wertart an den Aufrufer zurück.
                Return CType([Enum].Parse(GetType(FileINI.ValueKind), _TypeText_), FileINI.ValueKind)

            ' Fängt Lesefehler beim Ermitteln der Wertart ab, damit eine fehlende Typangabe als Nothing gemeldet wird.
            Catch _Exception_ As System.Exception

                ' Meldet eine nicht ermittelbare Wertart, damit der Aufrufer unvollständige Wertdatensätze erkennen kann.
                Return Nothing

            End Try

        End Function

        ''' <summary>
        ''' Entfernt einen Wert aus dem angegebenen Schlüsselpfad.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <param name="_INIValueName_">Der Name des INI-Werts, der gelesen, geschrieben, geprüft oder gelöscht werden soll.</param>
        ''' <returns>Ein Ergebniswert aus FileINI.Value.Result.Delete, der das Löschen eines Werts als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
        Public Shared Function [Delete](_FilePath_ As String, _INIKeyPath_ As String, _INIValueName_ As String) As FileINI.Value.Result.Delete

            ' Sichert das Entfernen des INI-Werts ab, damit Delete.Error bei unerwarteten Strukturfehlern zurückgegeben wird.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                    Return FileINI.Value.Result.Delete.InvalidFilePath

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _INIKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return FileINI.Value.Result.Delete.InvalidKeyPath

                End If

                ' Bricht ab, wenn kein Wertname übergeben wurde, weil der Settings-Wert sonst nicht eindeutig adressiert werden kann.
                If _INIValueName_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Wertnamen, damit der Aufrufer fehlerhafte Wertbezeichner gezielt korrigieren kann.
                    Return FileINI.Value.Result.Delete.InvalidValueName

                End If

                ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
                Dim _CleanFilePath_ As String = System.IO.Path.GetFullPath(_FilePath_.Trim())

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _INIKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt eine fehlende Datei, damit der Lesevorgang einen definierten Leer- oder Fehlerfall behandeln kann.
                If System.IO.File.Exists(_CleanFilePath_) = False Then

                    ' Meldet eine fehlende Datei, weil der angeforderte Speicherinhalt nicht gelesen werden kann.
                    Return FileINI.Value.Result.Delete.FileNotFound

                End If

                ' Prüft das ReadOnly-Attribut der Datei, damit ein schreibgeschützter Speicherort nicht verändert wird.
                If (System.IO.File.GetAttributes(_CleanFilePath_) And System.IO.FileAttributes.ReadOnly) = System.IO.FileAttributes.ReadOnly Then

                    ' Meldet einen schreibgeschützten Speicherort, weil die Datei nicht sicher geändert werden darf.
                    Return FileINI.Value.Result.Delete.ReadOnly

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet ReadError für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                    Return FileINI.Value.Result.Delete.ReadError

                End If

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet KeyNotFound für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                    Return FileINI.Value.Result.Delete.KeyNotFound

                End If

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_(_CleanKeyPath_).ContainsKey(_INIValueName_) = False Then

                    ' Meldet ValueNotFound für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                    Return FileINI.Value.Result.Delete.ValueNotFound

                End If

                ' Entfernt den vorhandenen Eintrag, damit der Speicherzustand dem gewünschten Ergebnis entspricht.
                _Settings_(_CleanKeyPath_).Remove(_INIValueName_)

                ' Wertet den Speichervorgang aus, damit nur ein tatsächlich geschriebener Settings-Zustand als Erfolg gemeldet wird.
                If FileINI.Save(_CleanFilePath_, _Settings_) = FileINI.Result.Save.Success Then

                    ' Bestätigt das erfolgreiche Löschen, nachdem der Wert aus der INI-Struktur entfernt wurde.
                    Return FileINI.Value.Result.Delete.Success

                End If

                ' Meldet WriteError für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Value.Result.Delete.WriteError

            ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
            Catch _Exception_ As System.UnauthorizedAccessException

                ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
                Return FileINI.Value.Result.Delete.AccessDenied

            ' Meldet Datei- oder Gerätefehler beim Löschen über den passenden Fehlercode, damit der Aufrufer Dateisystemprobleme getrennt behandeln kann.
            Catch _Exception_ As System.IO.IOException

                ' Meldet WriteError für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Value.Result.Delete.WriteError

            ' Meldet FileINI.Value.Result.Delete.Error, wenn der Wert wegen eines unerwarteten Fehlers nicht gelöscht werden konnte.
            Catch _Exception_ As System.Exception

                ' Meldet FileINI.Value.Result.Delete.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
                Return FileINI.Value.Result.Delete.Error

            End Try

        End Function

        ''' <summary>
        ''' Prüft, ob ein Wert im angegebenen Schlüsselpfad vorhanden ist.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <param name="_INIValueName_">Der Name des INI-Werts, der gelesen, geschrieben, geprüft oder gelöscht werden soll.</param>
        ''' <returns>Ein Ergebniswert aus FileINI.Value.Result.Exists, der die Existenzprüfung eines Werts als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
        Public Shared Function [Exists](_FilePath_ As String, _INIKeyPath_ As String, _INIValueName_ As String) As FileINI.Value.Result.Exists

            ' Sichert die Wertprüfung ab, damit Exists.Error bei unerwarteten Lesefehlern zurückgegeben wird.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                    Return FileINI.Value.Result.Exists.InvalidFilePath

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _INIKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return FileINI.Value.Result.Exists.InvalidKeyPath

                End If

                ' Bricht ab, wenn kein Wertname übergeben wurde, weil der Settings-Wert sonst nicht eindeutig adressiert werden kann.
                If _INIValueName_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Wertnamen, damit der Aufrufer fehlerhafte Wertbezeichner gezielt korrigieren kann.
                    Return FileINI.Value.Result.Exists.InvalidValueName

                End If

                ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
                Dim _CleanFilePath_ As String = System.IO.Path.GetFullPath(_FilePath_.Trim())

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _INIKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt eine fehlende Datei, damit der Lesevorgang einen definierten Leer- oder Fehlerfall behandeln kann.
                If System.IO.File.Exists(_CleanFilePath_) = False Then

                    ' Meldet eine fehlende Datei, weil der angeforderte Speicherinhalt nicht gelesen werden kann.
                    Return FileINI.Value.Result.Exists.FileNotFound

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet FileINI.Value.Result.Exists.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
                    Return FileINI.Value.Result.Exists.Error

                End If

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet KeyNotFound für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                    Return FileINI.Value.Result.Exists.KeyNotFound

                End If

                ' Erkennt einen bereits vorhandenen Wert, damit der Aufrufer zwischen Neuanlage, Aktualisierung und vorhandenem Zustand unterscheiden kann.
                If _Settings_(_CleanKeyPath_).ContainsKey(_INIValueName_) = True Then

                    ' Meldet einen vorhandenen Eintrag, damit der Aufrufer den gefundenen Zustand eindeutig auswerten kann.
                    Return FileINI.Value.Result.Exists.Exists

                End If

                ' Meldet einen nicht vorhandenen Eintrag, damit der Aufrufer den fehlenden Zustand eindeutig auswerten kann.
                Return FileINI.Value.Result.Exists.NotExists

            ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
            Catch _Exception_ As System.UnauthorizedAccessException

                ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
                Return FileINI.Value.Result.Exists.AccessDenied

            ' Meldet Datei- oder Gerätefehler beim Existenzprüfung, damit der Aufrufer Lese- oder Schreibprobleme über den passenden Fehlercode erkennt.
            Catch _Exception_ As System.IO.IOException

                ' Meldet ReadError für die Wertoperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Value.Result.Exists.ReadError

            ' Meldet FileINI.Value.Result.Exists.Error, wenn die Wertprüfung wegen eines unerwarteten Fehlers nicht abgeschlossen werden konnte.
            Catch _Exception_ As System.Exception

                ' Meldet FileINI.Value.Result.Exists.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
                Return FileINI.Value.Result.Exists.Error

            End Try

        End Function

        ''' <summary>
        ''' Gibt die Namen der Werte im angegebenen Schlüsselpfad zurück.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <returns>Die ermittelten Unterschlüsselnamen oder Nothing, wenn die Schlüsselstruktur nicht gelesen werden konnte.</returns>
        Public Shared Function [GetValueNames](_FilePath_ As String, _INIKeyPath_ As String) As List(Of String)

            ' Meldet einen Fehler beim Ermitteln der Wertnamen, damit eine nicht lesbare Wertliste als Nothing gemeldet werden kann.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True OrElse _INIKeyPath_ Is Nothing = True Then

                    ' Meldet eine nicht ermittelbare Wertnamenliste, damit der Aufrufer Lesefehler von einer leeren Liste unterscheiden kann.
                    Return Nothing

                End If

                ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
                Dim _CleanFilePath_ As String = System.IO.Path.GetFullPath(_FilePath_.Trim())

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _INIKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_ Is Nothing = True OrElse _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet eine nicht ermittelbare Wertnamenliste, damit der Aufrufer Lesefehler von einer leeren Liste unterscheiden kann.
                    Return Nothing

                End If

                ' Gibt eine unabhängige Kopie der Argumentliste zurück, damit der Aufrufer die interne Arbeitsliste nicht unbeabsichtigt verändert.
                Return New List(Of String)(_Settings_(_CleanKeyPath_).Keys)

            ' Fängt Lesefehler beim Ermitteln der Wertnamen ab, damit eine nicht lesbare Wertliste als Nothing gemeldet wird.
            Catch _Exception_ As System.Exception

                ' Meldet eine nicht ermittelbare Wertnamenliste, damit der Aufrufer Lesefehler von einer leeren Liste unterscheiden kann.
                Return Nothing

            End Try

        End Function

        ''' <summary>
        ''' Gibt die Anzahl der Werte im angegebenen Schlüsselpfad zurück.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <returns>Die Wertnamen des angegebenen Schlüsselpfads oder Nothing, wenn die Wertliste nicht gelesen werden konnte.</returns>
        Public Shared Function [GetValueCount](_FilePath_ As String, _INIKeyPath_ As String) As Integer?

            ' Meldet einen Fehler beim Zählen der Werte, damit der Aufrufer den Fehlerfall vom erfolgreichen Zählergebnis unterscheiden kann.
            Try

                ' Liest die vorhandenen Wertnamen des Schlüssels, damit die Wertanzahl ohne erneute Strukturabfrage ermittelt werden kann.
                Dim _ValueNames_ As List(Of String) = FileINI.Value.GetValueNames(_FilePath_, _INIKeyPath_)

                ' Prüft, ob der Wertnamenliste fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
                If _ValueNames_ Is Nothing = True Then

                    ' Meldet eine nicht ermittelbare Wertanzahl, damit der Aufrufer Lesefehler von einem gültigen Zählergebnis unterscheiden kann.
                    Return Nothing

                End If

                ' Gibt Wertnamen aus der Eigenschaft Count zurück, damit Anzahl der Werte den tatsächlich gelesenen Wert liefert.
                Return _ValueNames_.Count

            ' Fängt Lesefehler beim Zählen der Werte ab, damit eine nicht ermittelbare Anzahl als Nothing gemeldet wird.
            Catch _Exception_ As System.Exception

                ' Meldet eine nicht ermittelbare Wertanzahl, damit der Aufrufer Lesefehler von einem gültigen Zählergebnis unterscheiden kann.
                Return Nothing

            End Try

        End Function

    End Class

End Class