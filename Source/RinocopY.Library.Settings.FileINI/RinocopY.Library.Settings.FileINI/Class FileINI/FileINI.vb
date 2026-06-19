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

''' <summary>
''' Stellt Funktionen zum Laden, Speichern und Verwalten strukturierter Settings-Daten in INI-Dateien bereit.
''' </summary>
Partial Public Class FileINI

    ''' <summary>
    ''' Erstellt eine neue, leere Settings-Struktur mit gültigem Root-Schlüssel.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <returns>Ein Ergebniswert aus FileINI.Result.Create, der das Erstellen einer leeren INI-Datei als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
    Public Shared Function [Create](_FilePath_ As String) As FileINI.Result.Create

        ' Sichert das Erstellen der INI-Datei ab, damit Datei- und Pfadfehler über FileINI.Result.Create gemeldet werden.
        Try

            ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
            If _FilePath_ Is Nothing = True Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Create.InvalidFilePath

            End If

            ' Übernimmt den normalisierten Dateipfad für Erstellen, damit alle Dateizugriffe denselben vollständigen Zielpfad verwenden.
            Dim _CleanFilePath_ As String = _FilePath_.Trim()

            ' Erkennt einen leeren normalisierten Dateipfad, weil ohne echten Dateinamen kein Datei-Speicher adressiert werden kann.
            If _CleanFilePath_ = String.Empty Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Create.InvalidFilePath

            End If

            ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
            _CleanFilePath_ = System.IO.Path.GetFullPath(_CleanFilePath_)

            ' Erkennt einen Pfad ohne Dateinamen, damit ein Ordnerpfad nicht fälschlich als Settings-Datei verwendet wird.
            If System.IO.Path.GetFileName(_CleanFilePath_) = String.Empty Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Create.InvalidFilePath

            End If

            ' Prüft den Zielordner vor dem Schreiben, damit eine fehlende Ordnerstruktur als definierter Fehler gemeldet wird.
            If System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(_CleanFilePath_)) = False Then

                ' Meldet DirectoryNotFound für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Create.DirectoryNotFound

            End If

            ' Wertet den gefundenen Zustand aus, damit der Aufrufer ein eindeutiges Exists-Ergebnis erhält.
            If System.IO.File.Exists(_CleanFilePath_) = True Then

                ' Meldet einen bereits vorhandenen Eintrag, damit kein vorhandener Schlüssel oder Wert ungewollt erneut angelegt wird.
                Return FileINI.Result.Create.AlreadyExists

            End If

            ' Schreibt die vorbereiteten Daten in das Speicherziel, damit der neue Settings-Zustand dauerhaft abgelegt wird.
            System.IO.File.WriteAllText(_CleanFilePath_, "[\]" & System.Environment.NewLine, System.Text.Encoding.UTF8)

            ' Bestätigt das erfolgreiche Erstellen, nachdem die INI-Datei oder der Schlüsselpfad gespeichert wurde.
            Return FileINI.Result.Create.Success

        ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
        Catch _Exception_ As System.UnauthorizedAccessException

            ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
            Return FileINI.Result.Create.AccessDenied

        ' Meldet Datei- oder Gerätefehler beim Erstellen über den passenden Fehlercode, damit der Aufrufer Schreibprobleme getrennt behandeln kann.
        Catch _Exception_ As System.IO.IOException

            ' Meldet WriteError für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
            Return FileINI.Result.Create.WriteError

        ' Meldet FileINI.Result.Create.Error, wenn die INI-Datei wegen eines unerwarteten Fehlers nicht erstellt werden konnte.
        Catch _Exception_ As System.Exception

            ' Meldet FileINI.Result.Create.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
            Return FileINI.Result.Create.Error

        End Try

    End Function

    ''' <summary>
    ''' Verarbeitet die Settings-Struktur über der Vorgang Delete.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <returns>Ein Ergebniswert aus FileINI.Result.Delete, der das Löschen der INI-Datei als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
    Public Shared Function [Delete](_FilePath_ As String) As FileINI.Result.Delete

        ' Sichert das Löschen der INI-Datei ab, damit Dateisystemfehler über FileINI.Result.Delete gemeldet werden.
        Try

            ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
            If _FilePath_ Is Nothing = True Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Delete.InvalidFilePath

            End If

            ' Übernimmt den normalisierten Dateipfad für Löschen, damit alle Dateizugriffe denselben vollständigen Zielpfad verwenden.
            Dim _CleanFilePath_ As String = _FilePath_.Trim()

            ' Erkennt einen leeren normalisierten Dateipfad, weil ohne echten Dateinamen kein Datei-Speicher adressiert werden kann.
            If _CleanFilePath_ = String.Empty Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Delete.InvalidFilePath

            End If

            ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
            _CleanFilePath_ = System.IO.Path.GetFullPath(_CleanFilePath_)

            ' Erkennt eine fehlende Datei, damit der Lesevorgang einen definierten Leer- oder Fehlerfall behandeln kann.
            If System.IO.File.Exists(_CleanFilePath_) = False Then

                ' Meldet eine fehlende Datei, weil der angeforderte Speicherinhalt nicht gelesen werden kann.
                Return FileINI.Result.Delete.FileNotFound

            End If

            ' Prüft das ReadOnly-Attribut der Datei, damit ein schreibgeschützter Speicherort nicht verändert wird.
            If (System.IO.File.GetAttributes(_CleanFilePath_) And System.IO.FileAttributes.ReadOnly) = System.IO.FileAttributes.ReadOnly Then

                ' Meldet einen schreibgeschützten Speicherort, weil die Datei nicht sicher geändert werden darf.
                Return FileINI.Result.Delete.ReadOnly

            End If

            ' Entfernt den vorhandenen Eintrag, damit der Speicherzustand dem gewünschten Ergebnis entspricht.
            System.IO.File.Delete(_CleanFilePath_)

            ' Bestätigt das erfolgreiche Löschen, nachdem Datei, Schlüssel oder Wert aus der INI-Struktur entfernt wurde.
            Return FileINI.Result.Delete.Success

        ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
        Catch _Exception_ As System.UnauthorizedAccessException

            ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
            Return FileINI.Result.Delete.AccessDenied

        ' Meldet unerwartete Datei- oder INI-Fehler über den passenden Fehlercode, damit der Aufrufer keinen Ausnahmeabbruch behandeln muss.
        Catch _Exception_ As System.IO.IOException

            ' Meldet WriteError für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
            Return FileINI.Result.Delete.WriteError

        ' Meldet FileINI.Result.Delete.Error, wenn die INI-Datei wegen eines unerwarteten Fehlers nicht gelöscht werden konnte.
        Catch _Exception_ As System.Exception

            ' Meldet FileINI.Result.Delete.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
            Return FileINI.Result.Delete.Error

        End Try

    End Function

    ''' <summary>
    ''' Verarbeitet die Settings-Struktur über der Vorgang Exists.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <returns>Ein Ergebniswert aus FileINI.Result.Exists, der die Existenzprüfung der INI-Datei als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
    Public Shared Function [Exists](_FilePath_ As String) As FileINI.Result.Exists

        ' Sichert die Existenzprüfung der INI-Datei ab, damit Lesefehler über FileINI.Result.Exists gemeldet werden.
        Try

            ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
            If _FilePath_ Is Nothing = True Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Exists.InvalidFilePath

            End If

            ' Übernimmt den normalisierten Dateipfad für Existenzprüfung, damit alle Dateizugriffe denselben vollständigen Zielpfad verwenden.
            Dim _CleanFilePath_ As String = _FilePath_.Trim()

            ' Erkennt einen leeren normalisierten Dateipfad, weil ohne echten Dateinamen kein Datei-Speicher adressiert werden kann.
            If _CleanFilePath_ = String.Empty Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Exists.InvalidFilePath

            End If

            ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
            _CleanFilePath_ = System.IO.Path.GetFullPath(_CleanFilePath_)

            ' Wertet den gefundenen Zustand aus, damit der Aufrufer ein eindeutiges Exists-Ergebnis erhält.
            If System.IO.File.Exists(_CleanFilePath_) = True Then

                ' Meldet einen vorhandenen Eintrag, damit der Aufrufer den gefundenen Zustand eindeutig auswerten kann.
                Return FileINI.Result.Exists.Exists

            End If

            ' Meldet einen nicht vorhandenen Eintrag, damit der Aufrufer den fehlenden Zustand eindeutig auswerten kann.
            Return FileINI.Result.Exists.NotExists

        ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
        Catch _Exception_ As System.UnauthorizedAccessException

            ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
            Return FileINI.Result.Exists.AccessDenied

        ' Meldet unerwartete Datei- oder INI-Fehler über den passenden Fehlercode, damit der Aufrufer keinen Ausnahmeabbruch behandeln muss.
        Catch _Exception_ As System.IO.IOException

            ' Meldet ReadError für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
            Return FileINI.Result.Exists.ReadError

        ' Meldet FileINI.Result.Exists.Error, wenn die Existenzprüfung wegen eines unerwarteten Fehlers nicht abgeschlossen werden konnte.
        Catch _Exception_ As System.Exception

            ' Meldet FileINI.Result.Exists.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
            Return FileINI.Result.Exists.Error

        End Try

    End Function

    ''' <summary>
    ''' Leert eine vorhandene Settings-Struktur und stellt den Root-Schlüssel wieder her.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <returns>Ein Ergebniswert aus FileINI.Result.Clear, der das Leeren der INI-Datei als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
    Public Shared Function [Clear](_FilePath_ As String) As FileINI.Result.Clear

        ' Sichert das Leeren der INI-Datei ab, damit Schreibfehler über FileINI.Result.Clear gemeldet werden.
        Try

            ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
            If _FilePath_ Is Nothing = True Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Clear.InvalidFilePath

            End If

            ' Übernimmt den normalisierten Dateipfad für Leeren, damit alle Dateizugriffe denselben vollständigen Zielpfad verwenden.
            Dim _CleanFilePath_ As String = _FilePath_.Trim()

            ' Erkennt einen leeren normalisierten Dateipfad, weil ohne echten Dateinamen kein Datei-Speicher adressiert werden kann.
            If _CleanFilePath_ = String.Empty Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Clear.InvalidFilePath

            End If

            ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
            _CleanFilePath_ = System.IO.Path.GetFullPath(_CleanFilePath_)

            ' Erkennt eine fehlende Datei, damit der Lesevorgang einen definierten Leer- oder Fehlerfall behandeln kann.
            If System.IO.File.Exists(_CleanFilePath_) = False Then

                ' Meldet eine fehlende Datei, weil der angeforderte Speicherinhalt nicht gelesen werden kann.
                Return FileINI.Result.Clear.FileNotFound

            End If

            ' Prüft das ReadOnly-Attribut der Datei, damit ein schreibgeschützter Speicherort nicht verändert wird.
            If (System.IO.File.GetAttributes(_CleanFilePath_) And System.IO.FileAttributes.ReadOnly) = System.IO.FileAttributes.ReadOnly Then

                ' Meldet einen schreibgeschützten Speicherort, weil die Datei nicht sicher geändert werden darf.
                Return FileINI.Result.Clear.ReadOnly

            End If

            ' Schreibt die vorbereiteten Daten in das Speicherziel, damit der neue Settings-Zustand dauerhaft abgelegt wird.
            System.IO.File.WriteAllText(_CleanFilePath_, "[\]" & System.Environment.NewLine, System.Text.Encoding.UTF8)

            ' Meldet den erfolgreichen Abschluss von Leeren der Struktur, damit der Aufrufer den Vorgang als abgeschlossen behandeln kann.
            Return FileINI.Result.Clear.Success

        ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
        Catch _Exception_ As System.UnauthorizedAccessException

            ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
            Return FileINI.Result.Clear.AccessDenied

        ' Meldet unerwartete Datei- oder INI-Fehler über den passenden Fehlercode, damit der Aufrufer keinen Ausnahmeabbruch behandeln muss.
        Catch _Exception_ As System.IO.IOException

            ' Meldet WriteError für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
            Return FileINI.Result.Clear.WriteError

        ' Meldet FileINI.Result.Clear.Error, wenn die INI-Datei wegen eines unerwarteten Fehlers nicht geleert werden konnte.
        Catch _Exception_ As System.Exception

            ' Meldet FileINI.Result.Clear.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
            Return FileINI.Result.Clear.Error

        End Try

    End Function

    ''' <summary>
    ''' Lädt eine Settings-Struktur aus dem FileINI-Speicherziel.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <returns>Eine Dictionary-Struktur mit den ermittelten Daten; Nothing, wenn die Daten nicht gelesen werden konnten oder ein leeres Dictionary bei erfolgreicher Abfrage ohne Einträge.</returns>
    Public Shared Function [Load](_FilePath_ As String) As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))

        ' Sichert das Laden der INI-Datei ab, damit ungültige Inhalte oder Lesefehler als Nothing gemeldet werden.
        Try

            ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
            If _FilePath_ Is Nothing = True Then

                ' Meldet eine nicht ladbare INI-Settings-Struktur, damit der Aufrufer den Ladevorgang als fehlgeschlagen erkennt.
                Return Nothing

            End If

            ' Übernimmt den normalisierten Dateipfad für Laden, damit alle Dateizugriffe denselben vollständigen Zielpfad verwenden.
            Dim _CleanFilePath_ As String = _FilePath_.Trim()

            ' Erkennt einen leeren normalisierten Dateipfad, weil ohne echten Dateinamen kein Datei-Speicher adressiert werden kann.
            If _CleanFilePath_ = String.Empty Then

                ' Meldet eine nicht ladbare INI-Settings-Struktur, damit der Aufrufer den Ladevorgang als fehlgeschlagen erkennt.
                Return Nothing

            End If

            ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
            _CleanFilePath_ = System.IO.Path.GetFullPath(_CleanFilePath_)

            ' Erkennt eine fehlende Datei, damit der Lesevorgang einen definierten Leer- oder Fehlerfall behandeln kann.
            If System.IO.File.Exists(_CleanFilePath_) = False Then

                ' Meldet eine nicht ladbare INI-Settings-Struktur, damit der Aufrufer den Ladevorgang als fehlgeschlagen erkennt.
                Return Nothing

            End If

            ' Erstellt die Settings-Struktur mit Root-Schlüssel, damit nachfolgende Schlüssel- und Wertzugriffe eine gültige Datenbasis haben.
            Dim _Settings_ As New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))(StringComparer.OrdinalIgnoreCase)

            ' Erstellt die INI-Blockliste, damit Abschnittszeilen und Wertzeilen gemeinsam ausgewertet werden können.
            Dim _Blocks_ As New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, String)))(StringComparer.OrdinalIgnoreCase)

            ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
            Dim _CurrentKeyPath_ As String = "\"

            ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
            _Settings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

            ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
            _Blocks_("\") = New Dictionary(Of String, Dictionary(Of String, String))(StringComparer.OrdinalIgnoreCase)

            ' Liest die INI-Datei zeilenweise, damit Abschnitts- und Wertzeilen in die Settings-Struktur übernommen werden.
            For Each _Line_ As String In System.IO.File.ReadAllLines(_CleanFilePath_)

                ' Übernimmt die aktuell gelesene INI-Zeile, damit Schlüssel- und Wertdaten daraus ausgewertet werden können.
                Dim _CleanLine_ As String = _Line_.Trim()

                ' Erkennt eine leere serialisierte Zeile, damit sie beim Laden übersprungen werden kann.
                If _CleanLine_ = String.Empty Then

                    ' Überspringt diesen Eintrag, weil er keine verwertbaren Daten für die Rückgabe liefert.
                    Continue For

                End If

                ' Prüft bereinigte Zeile, damit Laden der Settings nur mit dem erwarteten Datenzustand fortgesetzt wird.
                If _CleanLine_.StartsWith("[") = True AndAlso _CleanLine_.EndsWith("]") = True Then

                    ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                    _CurrentKeyPath_ = _CleanLine_.Substring(1, _CleanLine_.Length - 2).Trim().Replace("/", "\")

                    ' Prüft aktueller Schlüsselpfad, damit Laden der Settings nur mit dem erwarteten Datenzustand fortgesetzt wird.
                    If _CurrentKeyPath_ = String.Empty Then

                        ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                        _CurrentKeyPath_ = "\"

                    End If

                    ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                    If _CurrentKeyPath_.StartsWith("\") = False Then

                        ' Normalisiert den aktueller Schlüsselpfad, damit führende und abschließende Backslashes intern eindeutig behandelt werden.
                        _CurrentKeyPath_ = "\" & _CurrentKeyPath_.Trim("\"c)

                    End If

                    ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                    If _CurrentKeyPath_ <> "\" AndAlso _CurrentKeyPath_.EndsWith("\") = True AndAlso _CurrentKeyPath_.Trim("\"c) <> String.Empty Then

                        ' Normalisiert den aktueller Schlüsselpfad, damit führende und abschließende Backslashes intern eindeutig behandelt werden.
                        _CurrentKeyPath_ = "\" & _CurrentKeyPath_.Trim("\"c)

                    End If

                    ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                    If _Settings_.ContainsKey(_CurrentKeyPath_) = False Then

                        ' Erstellt eine Dictionary-Struktur mit ordinalem Textvergleich, damit Schlüssel- und Wertnamen einheitlich verglichen werden.
                        _Settings_(_CurrentKeyPath_) = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                    End If

                    ' Prüft, ob der benötigte Schlüsselpfad im Settings-Dictionary fehlt, damit fehlende Bereiche nicht wie vorhandene Daten behandelt werden.
                    If _Blocks_.ContainsKey(_CurrentKeyPath_) = False Then

                        ' Erstellt eine Dictionary-Struktur mit ordinalem Textvergleich, damit Schlüssel- und Wertnamen einheitlich verglichen werden.
                        _Blocks_(_CurrentKeyPath_) = New Dictionary(Of String, Dictionary(Of String, String))(StringComparer.OrdinalIgnoreCase)

                    End If

                    ' Überspringt diesen Eintrag, weil er keine verwertbaren Daten für die Rückgabe liefert.
                    Continue For

                End If

                ' Wertet den gefundenen Zustand aus, damit der Aufrufer ein eindeutiges Exists-Ergebnis erhält.
                If _CleanLine_.Contains("=") = True Then

                    ' Ermittelt die Trennposition zwischen Wertname und Wertinhalt in der aktuellen INI-Zeile.
                    Dim _EqualIndex_ As Integer = _CleanLine_.IndexOf("="c)

                    ' Übernimmt den Wertnamen aus der linken Seite der INI-Zeile.
                    Dim _Name_ As String = _CleanLine_.Substring(0, _EqualIndex_).Trim()

                    ' Übernimmt den gespeicherten Wertinhalt aus der rechten Seite der INI-Zeile.
                    Dim _Data_ As String = _CleanLine_.Substring(_EqualIndex_ + 1).Trim()

                    ' Initialisiert die Erkennung von Anführungszeichen, bevor der INI-Wert zeichenweise ausgewertet wird.
                    Dim _Quote_ As String = Chr(34)

                    ' Prüft Name, damit Laden der Settings nur mit dem erwarteten Datenzustand fortgesetzt wird.
                    If _Name_.StartsWith(_Quote_) = True AndAlso _Name_.EndsWith(_Quote_) = True AndAlso _Name_.Length >= 2 Then

                        ' Entfernt umschließende Anführungszeichen vom Wertnamen, damit der Name ohne INI-Escape-Zeichen gespeichert wird.
                        _Name_ = _Name_.Substring(1, _Name_.Length - 2)

                    End If

                    ' Prüft Data, damit Laden der Settings nur mit dem erwarteten Datenzustand fortgesetzt wird.
                    If _Data_.StartsWith(_Quote_) = True AndAlso _Data_.EndsWith(_Quote_) = True AndAlso _Data_.Length >= 2 Then

                        ' Entfernt umschließende Anführungszeichen von den Wertdaten, damit der gespeicherte Text ohne INI-Escape-Zeichen verarbeitet wird.
                        _Data_ = _Data_.Substring(1, _Data_.Length - 2)

                    End If

                    ' Prüft Name, damit Laden der Settings nur mit dem erwarteten Datenzustand fortgesetzt wird.
                    If _Name_.StartsWith("Value.") = True Then

                        ' Zerlegt den gespeicherten Wertdatensatz in Inhalt und Wertart.
                        Dim _Parts_ As String() = _Name_.Split("."c)

                        ' Erkennt einen vollständig zerlegten XML-Pfad, damit KeyPath, ValueName und Feldname getrennt verarbeitet werden.
                        If _Parts_.Length = 3 Then

                            ' Übernimmt den Listenindex des aktuellen MultiString-Eintrags aus der sortierten INI-Darstellung.
                            Dim _Index_ As String = _Parts_(1)

                            ' Übernimmt das aktuelle Feld aus dem geladenen Wertdatensatz.
                            Dim _Field_ As String = _Parts_(2)

                            ' Prüft, ob der benötigte Schlüsselpfad im Settings-Dictionary fehlt, damit fehlende Bereiche nicht wie vorhandene Daten behandelt werden.
                            If _Blocks_(_CurrentKeyPath_).ContainsKey(_Index_) = False Then

                                ' Erstellt eine Dictionary-Struktur mit ordinalem Textvergleich, damit Schlüssel- und Wertnamen einheitlich verglichen werden.
                                _Blocks_(_CurrentKeyPath_)(_Index_) = New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

                            End If

                            ' Übernimmt die Eigenschaft in den Ergebniseintrag, damit dieser Systemdatensatz vollständig beschrieben ist.
                            _Blocks_(_CurrentKeyPath_)(_Index_)(_Field_) = _Data_

                        End If

                    End If

                End If

            Next

            ' Durchläuft die geladenen INI-Datensätze, damit Schlüsselpfade und Werte in die Dictionary-Struktur übernommen werden.
            For Each _KeyBlock_ As KeyValuePair(Of String, Dictionary(Of String, Dictionary(Of String, String))) In _Blocks_

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_.ContainsKey(_KeyBlock_.Key) = False Then

                    ' Erstellt eine Dictionary-Struktur mit ordinalem Textvergleich, damit Schlüssel- und Wertnamen einheitlich verglichen werden.
                    _Settings_(_KeyBlock_.Key) = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                End If

                ' Durchläuft die geladenen INI-Datensätze, damit Schlüsselpfade und Werte in die Dictionary-Struktur übernommen werden.
                For Each _ValueBlock_ As KeyValuePair(Of String, Dictionary(Of String, String)) In _KeyBlock_.Value

                    ' Prüft, ob der benötigte Schlüsselpfad im Settings-Dictionary fehlt, damit fehlende Bereiche nicht wie vorhandene Daten behandelt werden.
                    If _ValueBlock_.Value.ContainsKey("Name") = False OrElse _ValueBlock_.Value.ContainsKey("Data") = False OrElse _ValueBlock_.Value.ContainsKey("Type") = False Then

                        ' Überspringt diesen Eintrag, weil er keine verwertbaren Daten für die Rückgabe liefert.
                        Continue For

                    End If

                    ' Übernimmt wertname für Laden, damit der INI-Datensatz fachlich ausgewertet werden kann.
                    Dim _ValueName_ As String = _ValueBlock_.Value("Name")

                    ' Übernimmt textdarstellung des wertinhalts für Laden, damit der INI-Datensatz fachlich ausgewertet werden kann.
                    Dim _ValueDataText_ As String = _ValueBlock_.Value("Data")

                    ' Übernimmt textdarstellung der wertart für Laden, damit der INI-Datensatz fachlich ausgewertet werden kann.
                    Dim _ValueTypeText_ As String = _ValueBlock_.Value("Type")

                    ' Erstellt den Wertdatensatz mit Wertinhalt und Wertart, damit Wertinhalt und Werttyp gemeinsam gespeichert werden.
                    Dim _ValueDictionary_ As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)

                    ' Wertet Laden der Settings über eine Fallauswahl aus, damit jeder bekannte Wert gezielt behandelt wird.
                    Select Case _ValueTypeText_

                        ' Behandelt den Wert "String", "ExpandString", damit dieser Fall in Load eindeutig abgebildet wird.
                        Case "String", "ExpandString"

                            ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                            _ValueDictionary_("Data") = _ValueDataText_

                        ' Behandelt den Wert "DWord", damit dieser Fall in Load eindeutig abgebildet wird.
                        Case "DWord"

                            ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                            _ValueDictionary_("Data") = CInt(_ValueDataText_)

                        ' Behandelt den Wert "QWord", damit dieser Fall in Load eindeutig abgebildet wird.
                        Case "QWord"

                            ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                            _ValueDictionary_("Data") = CLng(_ValueDataText_)

                        ' Behandelt den Wert "Binary", damit dieser Fall in Load eindeutig abgebildet wird.
                        Case "Binary"

                            ' Erstellt die Byteliste, damit gespeicherte Hexwerte wieder zu Binärdaten zusammengesetzt werden.
                            Dim _ByteList_ As New List(Of Byte)

                            ' Prüft, ob serialisierte Wertdaten vorhanden sind, damit nur echte Daten in die Settings-Struktur übernommen werden.
                            If _ValueDataText_ <> String.Empty Then

                                ' Durchläuft die kommagetrennten Hex-Werte, damit die gespeicherte Binärdarstellung wieder als Bytearray entsteht.
                                For Each _HexPart_ As String In _ValueDataText_.Split(","c)

                                    ' Fügt den aktuellen Datensatz zur Rückgabe von Laden der Settings hinzu, damit der Aufrufer die gefundene Information erhält.
                                    _ByteList_.Add(Convert.ToByte(_HexPart_, 16))

                                Next

                            End If

                            ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                            _ValueDictionary_("Data") = _ByteList_.ToArray()

                        ' Behandelt den Wert "MultiString", damit dieser Fall in Load eindeutig abgebildet wird.
                        Case "MultiString"

                            ' Erkennt leere serialisierte Wertdaten, damit der leere Wert bewusst und typgerecht rekonstruiert wird.
                            If _ValueDataText_ = String.Empty Then

                                ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                                _ValueDictionary_("Data") = New String() {}

                            ' Zerlegt vorhandene MultiString-Daten in einzelne Werte, wenn der gespeicherte Text nicht leer ist.
                            Else

                                ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                                _ValueDictionary_("Data") = _ValueDataText_.Split("|"c)

                            End If

                        ' Behandelt den Wert Else, damit dieser Fall in Load eindeutig abgebildet wird.
                        Case Else

                            ' Überspringt diesen Eintrag, weil er keine verwertbaren Daten für die Rückgabe liefert.
                            Continue For

                    End Select

                    ' Speichert die Wertart als Text, damit der Wert später typgerecht rekonstruiert werden kann.
                    _ValueDictionary_("Type") = _ValueTypeText_

                    ' Überträgt den gelesenen INI-Wert in die Settings-Struktur.
                    _Settings_(_KeyBlock_.Key)(_ValueName_) = _ValueDictionary_

                Next

            Next

            ' Gibt die vollständig geladene Settings-Struktur an den Aufrufer zurück.
            Return _Settings_

        ' Meldet einen Fehler beim Laden der INI-Settings, damit eine nicht lesbare Datei als Nothing gemeldet wird.
        Catch _Exception_ As System.Exception

            ' Meldet eine nicht ladbare INI-Settings-Struktur, damit der Aufrufer den Ladevorgang als fehlgeschlagen erkennt.
            Return Nothing

        End Try

    End Function

    ''' <summary>
    ''' Speichert eine Settings-Struktur im FileINI-Speicherziel.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
    ''' <returns>Ein Ergebniswert aus FileINI.Result.Save, der das Speichern der INI-Settings als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
    Public Shared Function [Save](_FilePath_ As String, _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))) As FileINI.Result.Save

        ' Sichert das Speichern der INI-Struktur ab, damit Dateifehler über FileINI.Result.Save gemeldet werden.
        Try

            ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
            If _FilePath_ Is Nothing = True Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Save.InvalidFilePath

            End If

            ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
            If _Settings_ Is Nothing = True Then

                ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Save.InvalidValue

            End If

            ' Übernimmt den normalisierten Dateipfad für Speichern, damit alle Dateizugriffe denselben vollständigen Zielpfad verwenden.
            Dim _CleanFilePath_ As String = _FilePath_.Trim()

            ' Erkennt einen leeren normalisierten Dateipfad, weil ohne echten Dateinamen kein Datei-Speicher adressiert werden kann.
            If _CleanFilePath_ = String.Empty Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Save.InvalidFilePath

            End If

            ' Bereinigt den Dateipfad über die .NET-Pfadlogik, damit spätere Dateioperationen mit einem eindeutigen vollständigen Pfad arbeiten.
            _CleanFilePath_ = System.IO.Path.GetFullPath(_CleanFilePath_)

            ' Prüft den Zielordner vor dem Schreiben, damit eine fehlende Ordnerstruktur als definierter Fehler gemeldet wird.
            If System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(_CleanFilePath_)) = False Then

                ' Meldet DirectoryNotFound für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Save.DirectoryNotFound

            End If

            ' Verhindert das Schreiben in eine schreibgeschützte Datei, damit vorhandene Settings nicht durch einen unzulässigen Schreibversuch beschädigt werden.
            If System.IO.File.Exists(_CleanFilePath_) = True AndAlso (System.IO.File.GetAttributes(_CleanFilePath_) And System.IO.FileAttributes.ReadOnly) = System.IO.FileAttributes.ReadOnly Then

                ' Meldet einen schreibgeschützten Speicherort, weil die Datei nicht sicher geändert werden darf.
                Return FileINI.Result.Save.ReadOnly

            End If

            ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
            If _Settings_.ContainsKey("\") = False Then

                ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
                _Settings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

            End If

            ' Sichert die vorhandenen Schlüsselpfade, damit die Datei beim Speichern in stabiler Reihenfolge neu aufgebaut werden kann.
            Dim _OriginalKeyPaths_ As New List(Of String)(_Settings_.Keys)

            ' Durchläuft die vorhandenen Schlüsselpfade, damit abhängige Unterschlüssel in die Löschliste aufgenommen werden.
            For Each _OriginalKeyPath_ As String In _OriginalKeyPaths_

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _ParentKeyPath_ As String = If(_OriginalKeyPath_ Is Nothing, "\", _OriginalKeyPath_.Trim().Replace("/", "\"))

                ' Erkennt den Root-Schlüssel, damit Root und Unterpfade beim Lesen und Schreiben getrennt behandelt werden.
                If _ParentKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _ParentKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _ParentKeyPath_.StartsWith("\") = False Then

                    ' Normalisiert den übergeordneter Schlüsselpfad, damit führende und abschließende Backslashes intern eindeutig behandelt werden.
                    _ParentKeyPath_ = "\" & _ParentKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _ParentKeyPath_ <> "\" AndAlso _ParentKeyPath_.EndsWith("\") = True AndAlso _ParentKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Normalisiert den übergeordneter Schlüsselpfad, damit führende und abschließende Backslashes intern eindeutig behandelt werden.
                    _ParentKeyPath_ = "\" & _ParentKeyPath_.Trim("\"c)

                End If

                ' Prüft, ob ein Unterpfad statt des Root-Schlüssels vorliegt, damit übergeordnete Pfade korrekt gebildet werden.
                If _ParentKeyPath_ <> "\" Then

                    ' Startet den schrittweisen Pfadaufbau am Root-Schlüssel, damit jedes folgende Segment kontrolliert angefügt werden kann.
                    Dim _CreateKeyPath_ As String = "\"

                    ' Durchläuft die einzelnen Pfadsegmente, damit beim Erstellen auch fehlende Zwischenschlüssel angelegt werden.
                    For Each _KeyPart_ As String In _ParentKeyPath_.Trim("\"c).Split("\"c)

                        ' Überspringt leere Pfadsegmente, damit doppelte Backslashes keine künstlichen Zwischenschlüssel erzeugen.
                        If _KeyPart_ <> String.Empty Then

                            ' Erkennt den Start am Root-Schlüssel, damit das nächste Pfadsegment korrekt mit führendem Backslash angefügt wird.
                            If _CreateKeyPath_ = "\" Then

                                ' Normalisiert den Schlüsselpfad vor dem Speichern, damit der passende INI-Abschnitt geschrieben wird.
                                _CreateKeyPath_ = "\" & _KeyPart_

                            ' Ergänzt den nächsten Pfadabschnitt, nachdem der erste Schlüsselteil bereits vorbereitet wurde.
                            Else

                                ' Initialisiert den anzulegenden Schlüsselpfad, damit beim Speichern jeder fehlende Pfadabschnitt schrittweise erstellt werden kann.
                                _CreateKeyPath_ &= "\" & _KeyPart_

                            End If

                            ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                            If _Settings_.ContainsKey(_CreateKeyPath_) = False Then

                                ' Erstellt eine Dictionary-Struktur mit ordinalem Textvergleich, damit Schlüssel- und Wertnamen einheitlich verglichen werden.
                                _Settings_(_CreateKeyPath_) = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                            End If

                        End If

                    Next

                End If

            Next

            ' Erstellt die Ausgabeliste für die Datei, damit Schlüssel und Werte nacheinander serialisiert werden können.
            Dim _Lines_ As New List(Of String)

            ' Initialisiert die Maskierungslogik, bevor Werttexte in das INI-Format geschrieben werden.
            Dim _Quote_ As String = Chr(34)

            ' Durchläuft die Settings-Einträge für das Speichern der Settings, damit jeder Schlüssel- oder Wertdatensatz in die Settings-Struktur übernommen wird.
            For Each _KeyItem_ As KeyValuePair(Of String, Dictionary(Of String, Dictionary(Of String, Object))) In _Settings_.OrderBy(Function(_Item_) _Item_.Key)

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _KeyPath_ As String = If(_KeyItem_.Key Is Nothing, "\", _KeyItem_.Key.Trim().Replace("/", "\"))

                ' Erkennt den Root-Schlüssel, damit Root und Unterpfade beim Lesen und Schreiben getrennt behandelt werden.
                If _KeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _KeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _KeyPath_.StartsWith("\") = False Then

                    ' Normalisiert den Schlüsselpfad, damit führende und abschließende Backslashes intern eindeutig behandelt werden.
                    _KeyPath_ = "\" & _KeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _KeyPath_ <> "\" AndAlso _KeyPath_.EndsWith("\") = True AndAlso _KeyPath_.Trim("\"c) <> String.Empty Then

                    ' Normalisiert den Schlüsselpfad, damit führende und abschließende Backslashes intern eindeutig behandelt werden.
                    _KeyPath_ = "\" & _KeyPath_.Trim("\"c)

                End If

                ' Fügt den aktuellen Datensatz zur Rückgabe beim Speichern der Settings hinzu, damit die gefundene Information im Ergebnis enthalten ist.
                _Lines_.Add("[" & _KeyPath_ & "]")

                ' Initialisiert den laufenden Wertindex, damit mehrteilige Wertdaten in stabiler Reihenfolge gespeichert werden.
                Dim _ValueIndex_ As Integer = 1

                ' Durchläuft die Settings-Einträge für das Speichern der Settings, damit jeder Schlüssel- oder Wertdatensatz in die Settings-Struktur übernommen wird.
                For Each _ValueItem_ As KeyValuePair(Of String, Dictionary(Of String, Object)) In _KeyItem_.Value

                    ' Prüft, ob der benötigte Schlüsselpfad im Settings-Dictionary fehlt, damit fehlende Bereiche nicht wie vorhandene Daten behandelt werden.
                    If _ValueItem_.Value.ContainsKey("Data") = False OrElse _ValueItem_.Value.ContainsKey("Type") = False Then

                        ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                        Return FileINI.Result.Save.InvalidValue

                    End If

                    ' Initialisiert den Wertnamen, bevor die einzelnen Wertdatensätze geschrieben werden.
                    Dim _ValueName_ As String = If(_ValueItem_.Key Is Nothing, String.Empty, _ValueItem_.Key)

                    ' Liest den gespeicherten Typtext aus der Settings-Struktur, damit die Wertdaten mit der passenden Datenart verarbeitet werden.
                    Dim _TypeText_ As String = CStr(_ValueItem_.Value("Type"))

                    ' Übernimmt wertdaten für Speichern, damit der INI-Datensatz fachlich ausgewertet werden kann.
                    Dim _Data_ As Object = _ValueItem_.Value("Data")

                    ' Beginnt mit leerer Textdarstellung der Wertdaten, bevor der Wert je nach Typ serialisiert wird.
                    Dim _DataText_ As String = String.Empty

                    ' Ordnet die angegebene Wertart der gespeicherten Typbezeichnung zu, damit Wertinhalt und Wertart im Settings-Modell zusammenpassen.
                    Select Case _TypeText_

                        ' Behandelt den Wert "String", "ExpandString", damit dieser Fall in Save eindeutig abgebildet wird.
                        Case "String", "ExpandString"

                            ' Liest die gespeicherte Textform der Wertdaten, damit der Dateiinhalt wieder in den passenden Datentyp umgewandelt werden kann.
                            _DataText_ = CStr(_Data_)

                        ' Behandelt den Wert "DWord", damit dieser Fall in Save eindeutig abgebildet wird.
                        Case "DWord"

                            ' Liest die gespeicherte Textform der Wertdaten, damit der Dateiinhalt wieder in den passenden Datentyp umgewandelt werden kann.
                            _DataText_ = CStr(CInt(_Data_))

                        ' Behandelt den Wert "QWord", damit dieser Fall in Save eindeutig abgebildet wird.
                        Case "QWord"

                            ' Liest die gespeicherte Textform der Wertdaten, damit der Dateiinhalt wieder in den passenden Datentyp umgewandelt werden kann.
                            _DataText_ = CStr(CLng(_Data_))

                        ' Behandelt den Wert "Binary", damit dieser Fall in Save eindeutig abgebildet wird.
                        Case "Binary"

                            ' Wandelt den Wertinhalt in ein Bytearray um, damit Binärdaten bytegenau gespeichert werden können.
                            Dim _Bytes_ As Byte() = TryCast(_Data_, Byte())

                            ' Prüft, ob der Bytes fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
                            If _Bytes_ Is Nothing = True Then

                                ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                                Return FileINI.Result.Save.InvalidValue

                            End If

                            ' Erstellt die Hexwertliste, damit Binärdaten als kommagetrennte Textdarstellung gespeichert werden.
                            Dim _HexParts_ As New List(Of String)

                            ' Durchläuft die Binärdaten, damit jedes Byte als zweistelliger Hexwert gespeichert wird.
                            For Each _Byte_ As Byte In _Bytes_

                                ' Fügt den aktuellen Datensatz zur Rückgabe beim Speichern der Settings hinzu, damit die gefundene Information im Ergebnis enthalten ist.
                                _HexParts_.Add(_Byte_.ToString("X2"))

                            Next

                            ' Fasst die serialisierten Settings-Zeilen zusammen, damit der Text anschließend verschlüsselt oder gespeichert werden kann.
                            _DataText_ = String.Join(",", _HexParts_.ToArray())

                        ' Behandelt den Wert "MultiString", damit dieser Fall in Save eindeutig abgebildet wird.
                        Case "MultiString"

                            ' Wandelt den Wertinhalt in eine Zeichenkettenliste um, damit MultiString-Daten zeilengetreu gespeichert werden können.
                            Dim _Strings_ As String() = TryCast(_Data_, String())

                            ' Prüft, ob der Strings fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
                            If _Strings_ Is Nothing = True Then

                                ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                                Return FileINI.Result.Save.InvalidValue

                            End If

                            ' Fasst die serialisierten Settings-Zeilen zusammen, damit der Text anschließend verschlüsselt oder gespeichert werden kann.
                            _DataText_ = String.Join("|", _Strings_)

                        ' Behandelt den Wert Else, damit dieser Fall in Save eindeutig abgebildet wird.
                        Case Else

                            ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                            Return FileINI.Result.Save.InvalidValue

                    End Select

                    ' Ermittelt den Schlüsselpfad-Präfix, damit Unterschlüssel als INI-Abschnitte geschrieben werden können.
                    Dim _Prefix_ As String = "Value." & _ValueIndex_.ToString("0000")

                    ' Fügt den aktuellen Datensatz zur Rückgabe beim Speichern der Settings hinzu, damit die gefundene Information im Ergebnis enthalten ist.
                    _Lines_.Add(_Quote_ & _Prefix_ & ".Name" & _Quote_ & "=" & _Quote_ & _ValueName_ & _Quote_)

                    ' Fügt den aktuellen Datensatz zur Rückgabe beim Speichern der Settings hinzu, damit die gefundene Information im Ergebnis enthalten ist.
                    _Lines_.Add(_Quote_ & _Prefix_ & ".Data" & _Quote_ & "=" & _Quote_ & _DataText_ & _Quote_)

                    ' Fügt den aktuellen Datensatz zur Rückgabe beim Speichern der Settings hinzu, damit die gefundene Information im Ergebnis enthalten ist.
                    _Lines_.Add(_Quote_ & _Prefix_ & ".Type" & _Quote_ & "=" & _Quote_ & _TypeText_ & _Quote_)

                    ' Initialisiert Wertindex_ +, damit das Speichern der Settings vor der eigentlichen Abfrage einen eindeutigen Ausgangswert besitzt.
                    _ValueIndex_ += 1

                Next

                ' Fügt den aktuellen Datensatz zur Rückgabe beim Speichern der Settings hinzu, damit die gefundene Information im Ergebnis enthalten ist.
                _Lines_.Add(String.Empty)

            Next

            ' Schreibt die vorbereiteten Daten in das Speicherziel, damit der neue Settings-Zustand dauerhaft abgelegt wird.
            System.IO.File.WriteAllLines(_CleanFilePath_, _Lines_.ToArray(), System.Text.Encoding.UTF8)

            ' Meldet den erfolgreichen Abschluss beim Speichern der Settings, damit der Aufrufer der Vorgang als erledigt auswerten kann.
            Return FileINI.Result.Save.Success

        ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
        Catch _Exception_ As System.UnauthorizedAccessException

            ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
            Return FileINI.Result.Save.AccessDenied

        ' Meldet Datei- oder Gerätefehler beim Speichern der Settings über den passenden Fehlercode, damit der Aufrufer Schreibprobleme getrennt behandeln kann.
        Catch _Exception_ As System.IO.IOException

            ' Meldet WriteError für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
            Return FileINI.Result.Save.WriteError

        ' Meldet FileINI.Result.Save.Error, wenn die INI-Settings wegen eines unerwarteten Fehlers nicht gespeichert werden konnten.
        Catch _Exception_ As System.Exception

            ' Meldet FileINI.Result.Save.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
            Return FileINI.Result.Save.Error

        End Try

    End Function

    ''' <summary>
    ''' Lädt eine RSEV1-verschlüsselte Settings-Struktur aus dem FileINI-Speicherziel.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <param name="_EncryptedValueName_">Der Wertname, unter dem der verschlüsselte Settings-Block abgelegt oder gelesen wird.</param>
    ''' <param name="_EncryptionKey_">Der Schlüssel oder das Passwort, mit dem die Settings-Daten ver- oder entschlüsselt werden.</param>
    ''' <returns>Eine Dictionary-Struktur mit den ermittelten Daten; Nothing, wenn die Daten nicht gelesen werden konnten oder ein leeres Dictionary bei erfolgreicher Abfrage ohne Einträge.</returns>
    Public Shared Function [LoadEncrypted](_FilePath_ As String, _EncryptedValueName_ As String, _EncryptionKey_ As String) As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))

        ' Sichert das Laden verschlüsselter INI-Daten ab, damit beschädigte RSEV1-Container als Nothing gemeldet werden.
        Try

            ' Bricht die verschlüsselte Verarbeitung ab, wenn Name oder Schlüssel fehlen, weil der RSEV1-Block dann nicht sicher gelesen oder geschrieben werden kann.
            If _EncryptedValueName_ Is Nothing = True OrElse _EncryptedValueName_.Trim() = String.Empty Then

                ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
                Return Nothing

            End If

            ' Bricht die verschlüsselte Verarbeitung ab, wenn Name oder Schlüssel fehlen, weil der RSEV1-Block dann nicht sicher gelesen oder geschrieben werden kann.
            If _EncryptionKey_ Is Nothing = True OrElse _EncryptionKey_ = String.Empty Then

                ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
                Return Nothing

            End If

            ' Lädt die vorhandene Settings-Struktur aus dem Speicherziel, damit die verschlüsselten Containerdaten daraus gelesen werden können.
            Dim _ContainerSettings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.[Load](_FilePath_)

            ' Prüft, ob der Container Settings fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
            If _ContainerSettings_ Is Nothing = True Then

                ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
                Return Nothing

            End If

            ' Prüft, ob der benötigte Schlüsselpfad im Settings-Dictionary fehlt, damit fehlende Bereiche nicht wie vorhandene Daten behandelt werden.
            If _ContainerSettings_.ContainsKey("\") = False Then

                ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
                Return Nothing

            End If

            ' Übernimmt die bereinigten rsev1-wertnamen für verschlüsselten Ladevorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _CleanEncryptedValueName_ As String = _EncryptedValueName_.Trim()

            ' Prüft, ob der benötigte Schlüsselpfad im Settings-Dictionary fehlt, damit fehlende Bereiche nicht wie vorhandene Daten behandelt werden.
            If _ContainerSettings_("\").ContainsKey(_CleanEncryptedValueName_) = False Then

                ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
                Return Nothing

            End If

            ' Übernimmt den RSEV1-Text aus der Datei, bevor Salt, Initialisierungsvektor, Prüfsumme und Nutzdaten getrennt werden.
            Dim _EncryptedText_ As String = CStr(_ContainerSettings_("\")(_CleanEncryptedValueName_)("Data"))

            ' Übernimmt die rsev1-containerteile für verschlüsselten Ladevorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _EncryptedParts_ As String() = _EncryptedText_.Split(":"c)

            ' Prüft Aufbau und Kennung des verschlüsselten Containers, damit nur gültige RSEV1-Daten entschlüsselt werden.
            If _EncryptedParts_.Length <> 5 OrElse _EncryptedParts_(0) <> "RSEV1" Then

                ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
                Return Nothing

            End If

            ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Laden das Ergebnis einheitlich zurückgeben kann.
            Dim _Salt_ As Byte() = System.Convert.FromBase64String(_EncryptedParts_(1))

            ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Laden das Ergebnis einheitlich zurückgeben kann.
            Dim _IV_ As Byte() = System.Convert.FromBase64String(_EncryptedParts_(2))

            ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Laden das Ergebnis einheitlich zurückgeben kann.
            Dim _CipherBytes_ As Byte() = System.Convert.FromBase64String(_EncryptedParts_(3))

            ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Laden das Ergebnis einheitlich zurückgeben kann.
            Dim _StoredHmacBytes_ As Byte() = System.Convert.FromBase64String(_EncryptedParts_(4))

            ' Erstellt PBKDF2-Ableitungsobjekt, damit die FileINI-Vorgang verschlüsseltes Laden die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _DeriveBytes_ As New System.Security.Cryptography.Rfc2898DeriveBytes(_EncryptionKey_, _Salt_, 10000)

            ' Übernimmt die abgeleitete schlüsselbytes für verschlüsselten Ladevorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _DerivedBytes_ As Byte() = _DeriveBytes_.GetBytes(64)

            ' Entsorgt PBKDF2-Schlüsselableitung, damit verwaltete Ressourcen nach der Abfrage freigegeben werden.
            _DeriveBytes_.Dispose()

            ' Bereitet den AES-Schlüsselbereich vor, damit die Schlüsselableitung die Verschlüsselungsbytes getrennt ablegen kann.
            Dim _AesKey_ As Byte() = New Byte(31) {}

            ' Bereitet den HMAC-Schlüsselbereich vor, damit die Signaturprüfung eigene Prüfschlüssel verwendet.
            Dim _HmacKey_ As Byte() = New Byte(31) {}

            ' Kopiert die erste Hälfte der abgeleiteten Schlüsselbytes in den AES-Schlüssel, damit die Nutzdaten verschlüsselt oder entschlüsselt werden können.
            System.Buffer.BlockCopy(_DerivedBytes_, 0, _AesKey_, 0, 32)

            ' Kopiert die zweite Hälfte der abgeleiteten Schlüsselbytes in den HMAC-Schlüssel, damit der Container geprüft werden kann.
            System.Buffer.BlockCopy(_DerivedBytes_, 32, _HmacKey_, 0, 32)

            ' Bereitet den HMAC-Datenblock vor, damit Salt, IV und Ciphertext in derselben Reihenfolge signiert werden.
            Dim _HmacData_ As Byte() = New Byte(_Salt_.Length + _IV_.Length + _CipherBytes_.Length - 1) {}

            ' Kopiert den Salt in die HMAC-Prüfdaten, damit die Schlüsselableitung Bestandteil der Manipulationsprüfung ist.
            System.Buffer.BlockCopy(_Salt_, 0, _HmacData_, 0, _Salt_.Length)

            ' Kopiert den Initialisierungsvektor in die HMAC-Prüfdaten, damit auch der AES-Startwert gegen Manipulation geschützt ist.
            System.Buffer.BlockCopy(_IV_, 0, _HmacData_, _Salt_.Length, _IV_.Length)

            ' Kopiert den verschlüsselten Datenblock in die HMAC-Prüfdaten, damit Änderungen am Ciphertext erkannt werden.
            System.Buffer.BlockCopy(_CipherBytes_, 0, _HmacData_, _Salt_.Length + _IV_.Length, _CipherBytes_.Length)

            ' Erstellt die Prüfsumme, damit die FileINI-Vorgang verschlüsseltes Laden die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _Hmac_ As New System.Security.Cryptography.HMACSHA256(_HmacKey_)

            ' Übernimmt die berechnete hmac-bytes für verschlüsselten Ladevorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _CalculatedHmacBytes_ As Byte() = _Hmac_.ComputeHash(_HmacData_)

            ' Entsorgt Hmac, damit verwaltete Ressourcen nach der Abfrage freigegeben werden.
            _Hmac_.Dispose()

            ' Vergleicht die Länge der gespeicherten und berechneten Prüfsumme, damit manipulierte Container früh verworfen werden.
            If _StoredHmacBytes_.Length <> _CalculatedHmacBytes_.Length Then

                ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
                Return Nothing

            End If

            ' Setzt Hmac Valid auf True, damit der ermittelte Zustand im weiteren Ablauf eindeutig ausgewertet werden kann.
            Dim _HmacValid_ As Boolean = True

            ' Durchläuft den benötigten Indexbereich, damit alle Positionen kontrolliert verarbeitet werden.
            For _Index_ As Integer = 0 To _StoredHmacBytes_.Length - 1

                ' Vergleicht jedes HMAC-Byte, damit jede Änderung am verschlüsselten Container erkannt wird.
                If _StoredHmacBytes_(_Index_) <> _CalculatedHmacBytes_(_Index_) Then

                    ' Setzt Hmac Valid auf False, damit der ermittelte Zustand im weiteren Ablauf eindeutig ausgewertet werden kann.
                    _HmacValid_ = False

                End If

            Next

            ' Prüft Hmac Valid, damit Laden des RSEV1-Containers nur mit dem erwarteten Datenzustand fortgesetzt wird.
            If _HmacValid_ = False Then

                ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
                Return Nothing

            End If

            ' Erstellt das Kryptografieobjekt, damit der RSEV1-Block verschlüsselt, entschlüsselt oder geprüft werden kann.
            Dim _Aes_ As System.Security.Cryptography.Aes = System.Security.Cryptography.Aes.Create()

            ' Initialisiert AES-Schlüssellänge, damit das Laden des RSEV1-Containers vor der eigentlichen Abfrage einen eindeutigen Ausgangswert besitzt.
            _Aes_.KeySize = 256

            ' Initialisiert AES-Blockgröße, damit das Laden des RSEV1-Containers vor der eigentlichen Abfrage einen eindeutigen Ausgangswert besitzt.
            _Aes_.BlockSize = 128

            ' Erstellt das Kryptografieobjekt, damit der RSEV1-Block verschlüsselt, entschlüsselt oder geprüft werden kann.
            _Aes_.Mode = System.Security.Cryptography.CipherMode.CBC

            ' Erstellt das Kryptografieobjekt, damit der RSEV1-Block verschlüsselt, entschlüsselt oder geprüft werden kann.
            _Aes_.Padding = System.Security.Cryptography.PaddingMode.PKCS7

            ' Setzt den AES-Schlüssel für die Entschlüsselung des RSEV1-Containers.
            _Aes_.Key = _AesKey_

            ' Setzt den Initialisierungsvektor für die Entschlüsselung des RSEV1-Containers.
            _Aes_.IV = _IV_

            ' Übernimmt die decryptor für verschlüsselten Ladevorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _Decryptor_ As System.Security.Cryptography.ICryptoTransform = _Aes_.CreateDecryptor()

            ' Erstellt verschlüsselten Eingabestream, damit die FileINI-Vorgang verschlüsseltes Laden die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _CipherStream_ As New System.IO.MemoryStream(_CipherBytes_)

            ' Erstellt Kryptostream, damit die FileINI-Vorgang verschlüsseltes Laden die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _CryptoStream_ As New System.Security.Cryptography.CryptoStream(_CipherStream_, _Decryptor_, System.Security.Cryptography.CryptoStreamMode.Read)

            ' Erstellt Klartextspeicher, damit die FileINI-Vorgang verschlüsseltes Laden die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _PlainStream_ As New System.IO.MemoryStream()

            ' Kopiert den entschlüsselten Datenstrom in den Klartextspeicher, damit der ursprüngliche Settings-Text rekonstruiert werden kann.
            _CryptoStream_.CopyTo(_PlainStream_)

            ' Übernimmt die entschlüsselte bytes für verschlüsselten Ladevorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _PlainBytes_ As Byte() = _PlainStream_.ToArray()

            ' Schließt Klartextstream, damit das zugehörige Handle nach dem Zugriff nicht im Prozess offen bleibt.
            _PlainStream_.Close()

            ' Schließt Kryptostream, damit das zugehörige Handle nach dem Zugriff nicht im Prozess offen bleibt.
            _CryptoStream_.Close()

            ' Schließt Cipherstream, damit das zugehörige Handle nach dem Zugriff nicht im Prozess offen bleibt.
            _CipherStream_.Close()

            ' Entsorgt Decryptor, damit verwaltete Ressourcen nach der Abfrage freigegeben werden.
            _Decryptor_.Dispose()

            ' Entsorgt Aes, damit verwaltete Ressourcen nach der Abfrage freigegeben werden.
            _Aes_.Dispose()

            ' Bereitet die UTF-8-Umwandlung vor, damit Textdaten eindeutig in Bytes überführt werden können.
            Dim _SerializedText_ As String = System.Text.Encoding.UTF8.GetString(_PlainBytes_)

            ' Erstellt die Settings-Struktur mit Root-Schlüssel, damit nachfolgende Schlüssel- und Wertzugriffe eine gültige Datenbasis haben.
            Dim _Settings_ As New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))(StringComparer.OrdinalIgnoreCase)

            ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
            _Settings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

            ' Übernimmt die serialisierte zeilen für verschlüsselten Ladevorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _SerializedLines_ As String() = _SerializedText_.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Split(ChrW(10))

            ' Liest die INI-Datei zeilenweise, damit Abschnitts- und Wertzeilen in die Settings-Struktur übernommen werden.
            For Each _Line_ As String In _SerializedLines_

                ' Prüft, ob der Line fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
                If _Line_ Is Nothing = True OrElse _Line_ = String.Empty Then

                    ' Überspringt diesen Eintrag, weil er keine verwertbaren Daten für die Rückgabe liefert.
                    Continue For

                End If

                ' Prüft Line, damit Laden des RSEV1-Containers nur mit dem erwarteten Datenzustand fortgesetzt wird.
                If _Line_ = "RSEV1-DICTIONARY" Then

                    ' Überspringt diesen Eintrag, weil er keine verwertbaren Daten für die Rückgabe liefert.
                    Continue For

                End If

                ' Übernimmt die zeilenbestandteile für verschlüsselten Ladevorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
                Dim _LineParts_ As String() = _Line_.Split("|"c)

                ' Erkennt eine serialisierte Schlüsselzeile, damit der enthaltene KeyPath als Settings-Schlüssel angelegt wird.
                If _LineParts_.Length = 2 AndAlso _LineParts_(0) = "K" Then

                    ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Laden das Ergebnis einheitlich zurückgeben kann.
                    Dim _KeyPath_ As String = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(_LineParts_(1)))

                    ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                    If _Settings_.ContainsKey(_KeyPath_) = False Then

                        ' Erstellt eine Dictionary-Struktur mit ordinalem Textvergleich, damit Schlüssel- und Wertnamen einheitlich verglichen werden.
                        _Settings_(_KeyPath_) = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                    End If

                End If

                ' Erkennt eine serialisierte Wertzeile, damit KeyPath, Wertname, Typ und Daten wieder zusammengesetzt werden.
                If _LineParts_.Length = 5 AndAlso _LineParts_(0) = "V" Then

                    ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Laden das Ergebnis einheitlich zurückgeben kann.
                    Dim _KeyPath_ As String = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(_LineParts_(1)))

                    ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Laden das Ergebnis einheitlich zurückgeben kann.
                    Dim _ValueName_ As String = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(_LineParts_(2)))

                    ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Laden das Ergebnis einheitlich zurückgeben kann.
                    Dim _TypeText_ As String = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(_LineParts_(3)))

                    ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Laden das Ergebnis einheitlich zurückgeben kann.
                    Dim _DataText_ As String = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(_LineParts_(4)))

                    ' Bereitet den Wertinhalt vor, bevor Registry- oder Dateiwerte in die Settings-Struktur übernommen werden.
                    Dim _Data_ As Object = Nothing

                    ' Wertet Laden des RSEV1-Containers über eine Fallauswahl aus, damit jeder bekannte Wert gezielt behandelt wird.
                    Select Case _TypeText_

                        ' Behandelt den Wert "String", "ExpandString", damit dieser Fall in verschlüsseltes Laden eindeutig abgebildet wird.
                        Case "String", "ExpandString"

                            ' Verwendet den gelesenen Text unverändert als Settings-Wert.
                            _Data_ = _DataText_

                        ' Behandelt den Wert "DWord", damit dieser Fall in verschlüsseltes Laden eindeutig abgebildet wird.
                        Case "DWord"

                            ' Übernimmt den entschlüsselten Wertinhalt, damit die Settings-Struktur wieder mit den ursprünglichen Daten aufgebaut wird.
                            _Data_ = CInt(_DataText_)

                        ' Behandelt den Wert "QWord", damit dieser Fall in verschlüsseltes Laden eindeutig abgebildet wird.
                        Case "QWord"

                            ' Übernimmt den entschlüsselten Wertinhalt, damit die Settings-Struktur wieder mit den ursprünglichen Daten aufgebaut wird.
                            _Data_ = CLng(_DataText_)

                        ' Behandelt den Wert "Binary", damit dieser Fall in verschlüsseltes Laden eindeutig abgebildet wird.
                        Case "Binary"

                            ' Erstellt die Byteliste, damit gespeicherte Hexwerte wieder zu Binärdaten zusammengesetzt werden.
                            Dim _ByteList_ As New List(Of Byte)

                            ' Prüft, ob serialisierte Wertdaten vorhanden sind, damit nur echte Daten in die Settings-Struktur übernommen werden.
                            If _DataText_.Trim() <> String.Empty Then

                                ' Durchläuft die kommagetrennten Hex-Werte, damit die gespeicherte Binärdarstellung wieder als Bytearray entsteht.
                                For Each _HexPart_ As String In _DataText_.Split(","c)

                                    ' Fügt den aktuellen Datensatz zur Rückgabe von Laden des RSEV1-Containers hinzu, damit der Aufrufer die gefundene Information erhält.
                                    _ByteList_.Add(System.Convert.ToByte(_HexPart_.Trim(), 16))

                                Next

                            End If

                            ' Wandelt die gelesenen Bytewerte in ein Bytearray für den Binary-Wert um.
                            _Data_ = _ByteList_.ToArray()

                        ' Behandelt den Wert "MultiString", damit dieser Fall in verschlüsseltes Laden eindeutig abgebildet wird.
                        Case "MultiString"

                            ' Erkennt leere serialisierte Wertdaten, damit der leere Wert bewusst und typgerecht rekonstruiert wird.
                            If _DataText_ = String.Empty Then

                                ' Übernimmt den entschlüsselten Wertinhalt, damit die Settings-Struktur wieder mit den ursprünglichen Daten aufgebaut wird.
                                _Data_ = New String() {}

                            ' Zerlegt vorhandene MultiString-Daten aus dem RSEV1-Inhalt in einzelne Werte.
                            Else

                                ' Verwendet den gelesenen Text unverändert als Settings-Wert.
                                _Data_ = _DataText_.Split("|"c)

                            End If

                        ' Behandelt den Wert Else, damit dieser Fall in verschlüsseltes Laden eindeutig abgebildet wird.
                        Case Else

                            ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
                            Return Nothing

                    End Select

                    ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                    If _Settings_.ContainsKey(_KeyPath_) = False Then

                        ' Erstellt eine Dictionary-Struktur mit ordinalem Textvergleich, damit Schlüssel- und Wertnamen einheitlich verglichen werden.
                        _Settings_(_KeyPath_) = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                    End If

                    ' Erstellt den Wertdatensatz mit Wertinhalt und Wertart, damit Wertinhalt und Werttyp gemeinsam gespeichert werden.
                    Dim _ValueDictionary_ As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)

                    ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                    _ValueDictionary_("Data") = _Data_

                    ' Speichert die Wertart als Text, damit der Wert später typgerecht rekonstruiert werden kann.
                    _ValueDictionary_("Type") = _TypeText_

                    ' Speichert den entschlüsselten Wertdatensatz in der Settings-Struktur.
                    _Settings_(_KeyPath_)(_ValueName_) = _ValueDictionary_

                End If

            Next

            ' Gibt die vollständig geladene Settings-Struktur an den Aufrufer zurück.
            Return _Settings_

        ' Meldet einen Fehler beim Laden des RSEV1-Containers, damit beschädigte verschlüsselte Daten als Nothing gemeldet werden.
        Catch _Exception_ As System.Exception

            ' Meldet einen nicht auswertbaren RSEV1-Container, damit der Aufrufer beschädigte oder unvollständige verschlüsselte Daten erkennt.
            Return Nothing

        End Try

    End Function

    ''' <summary>
    ''' Speichert eine Settings-Struktur RSEV1-verschlüsselt im FileINI-Speicherziel.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
    ''' <param name="_EncryptedValueName_">Der Wertname, unter dem der verschlüsselte Settings-Block abgelegt oder gelesen wird.</param>
    ''' <param name="_EncryptionKey_">Der Schlüssel oder das Passwort, mit dem die Settings-Daten ver- oder entschlüsselt werden.</param>
    ''' <returns>Ein Ergebniswert aus FileINI.Result.Save, der das Speichern der INI-Settings als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
    Public Shared Function [SaveEncrypted](_FilePath_ As String, _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _EncryptedValueName_ As String, _EncryptionKey_ As String) As FileINI.Result.Save

        ' Sichert das Speichern verschlüsselter INI-Daten ab, damit RSEV1- oder Dateifehler über FileINI.Result.SaveEncrypted gemeldet werden.
        Try

            ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
            If _Settings_ Is Nothing = True Then

                ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Save.InvalidValue

            End If

            ' Bricht die verschlüsselte Verarbeitung ab, wenn Name oder Schlüssel fehlen, weil der RSEV1-Block dann nicht sicher gelesen oder geschrieben werden kann.
            If _EncryptedValueName_ Is Nothing = True OrElse _EncryptedValueName_.Trim() = String.Empty Then

                ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Save.InvalidValue

            End If

            ' Bricht die verschlüsselte Verarbeitung ab, wenn Name oder Schlüssel fehlen, weil der RSEV1-Block dann nicht sicher gelesen oder geschrieben werden kann.
            If _EncryptionKey_ Is Nothing = True OrElse _EncryptionKey_ = String.Empty Then

                ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Save.InvalidValue

            End If

            ' Erstellt serialized lines, damit die FileINI-Vorgang verschlüsseltes Speichern die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _SerializedLines_ As New List(Of String)

            ' Fügt den aktuellen Datensatz zur Rückgabe beim verschlüsselten Speichervorgang hinzu, damit die gefundene Information im Ergebnis enthalten ist.
            _SerializedLines_.Add("RSEV1-DICTIONARY")

            ' Durchläuft die Settings-Einträge für das Speichern des RSEV1-Containers, damit jeder Schlüssel- oder Wertdatensatz in die Settings-Struktur übernommen wird.
            For Each _KeyItem_ As KeyValuePair(Of String, Dictionary(Of String, Dictionary(Of String, Object))) In _Settings_

                ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Speichern das Ergebnis einheitlich zurückgeben kann.
                Dim _KeyPathBase64_ As String = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(_KeyItem_.Key))

                ' Fügt den aktuellen Datensatz zur Rückgabe beim verschlüsselten Speichervorgang hinzu, damit die gefundene Information im Ergebnis enthalten ist.
                _SerializedLines_.Add("K|" & _KeyPathBase64_)

                ' Verarbeitet den nächsten Schritt beim Speichern des RSEV1-Containers, damit der Codepfad für diese Vorgang nachvollziehbar bleibt.
                If _KeyItem_.Value Is Nothing = True Then

                    ' Überspringt diesen Eintrag, weil er keine verwertbaren Daten für die Rückgabe liefert.
                    Continue For

                End If

                ' Durchläuft die Settings-Einträge für das Speichern des RSEV1-Containers, damit jeder Schlüssel- oder Wertdatensatz in die Settings-Struktur übernommen wird.
                For Each _ValueItem_ As KeyValuePair(Of String, Dictionary(Of String, Object)) In _KeyItem_.Value

                    ' Erkennt einen bereits vorhandenen Schlüssel, damit der Vorgang keine vorhandene Settings-Struktur unbeabsichtigt überschreibt.
                    If _ValueItem_.Value Is Nothing = True OrElse _ValueItem_.Value.ContainsKey("Data") = False OrElse _ValueItem_.Value.ContainsKey("Type") = False Then

                        ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                        Return FileINI.Result.Save.InvalidValue

                    End If

                    ' Liest den gespeicherten Typtext aus der Settings-Struktur, damit die Wertdaten mit der passenden Datenart verarbeitet werden.
                    Dim _TypeText_ As String = CStr(_ValueItem_.Value("Type"))

                    ' Übernimmt die wertdaten für verschlüsselten Speichervorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
                    Dim _Data_ As Object = _ValueItem_.Value("Data")

                    ' Beginnt mit leerer Textdarstellung der Wertdaten, bevor der Wert je nach Typ serialisiert wird.
                    Dim _DataText_ As String = String.Empty

                    ' Ordnet die angegebene Wertart der gespeicherten Typbezeichnung zu, damit Wertinhalt und Wertart im Settings-Modell zusammenpassen.
                    Select Case _TypeText_

                        ' Behandelt den Wert "String", "ExpandString", damit dieser Fall in verschlüsseltes Speichern eindeutig abgebildet wird.
                        Case "String", "ExpandString"

                            ' Liest die gespeicherte Textform der Wertdaten, damit der Dateiinhalt wieder in den passenden Datentyp umgewandelt werden kann.
                            _DataText_ = CStr(_Data_)

                        ' Behandelt den Wert "DWord", damit dieser Fall in verschlüsseltes Speichern eindeutig abgebildet wird.
                        Case "DWord"

                            ' Wandelt den Wertinhalt in Text um, damit er in den verschlüsselten RSEV1-Container geschrieben werden kann.
                            _DataText_ = CInt(_Data_).ToString()

                        ' Behandelt den Wert "QWord", damit dieser Fall in verschlüsseltes Speichern eindeutig abgebildet wird.
                        Case "QWord"

                            ' Wandelt den Wertinhalt in Text um, damit er in den verschlüsselten RSEV1-Container geschrieben werden kann.
                            _DataText_ = CLng(_Data_).ToString()

                        ' Behandelt den Wert "Binary", damit dieser Fall in verschlüsseltes Speichern eindeutig abgebildet wird.
                        Case "Binary"

                            ' Wandelt den Wertinhalt in ein Bytearray um, damit Binärdaten bytegenau gespeichert werden können.
                            Dim _Bytes_ As Byte() = TryCast(_Data_, Byte())

                            ' Prüft, ob der Bytes fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
                            If _Bytes_ Is Nothing = True Then

                                ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                                Return FileINI.Result.Save.InvalidValue

                            End If

                            ' Erstellt die Hexwertliste, damit Binärdaten als kommagetrennte Textdarstellung gespeichert werden.
                            Dim _HexParts_ As New List(Of String)

                            ' Durchläuft die Binärdaten, damit jedes Byte als zweistelliger Hexwert gespeichert wird.
                            For Each _Byte_ As Byte In _Bytes_

                                ' Fügt den aktuellen Datensatz zur Rückgabe beim verschlüsselten Speichervorgang hinzu, damit die gefundene Information im Ergebnis enthalten ist.
                                _HexParts_.Add(_Byte_.ToString("X2"))

                            Next

                            ' Fasst die serialisierten Settings-Zeilen zusammen, damit der Text anschließend verschlüsselt oder gespeichert werden kann.
                            _DataText_ = String.Join(",", _HexParts_.ToArray())

                        ' Behandelt den Wert "MultiString", damit dieser Fall in verschlüsseltes Speichern eindeutig abgebildet wird.
                        Case "MultiString"

                            ' Wandelt den Wertinhalt in eine Zeichenkettenliste um, damit MultiString-Daten zeilengetreu gespeichert werden können.
                            Dim _Strings_ As String() = TryCast(_Data_, String())

                            ' Prüft, ob der Strings fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
                            If _Strings_ Is Nothing = True Then

                                ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                                Return FileINI.Result.Save.InvalidValue

                            End If

                            ' Fasst die serialisierten Settings-Zeilen zusammen, damit der Text anschließend verschlüsselt oder gespeichert werden kann.
                            _DataText_ = String.Join("|", _Strings_)

                        ' Behandelt den Wert Else, damit dieser Fall in verschlüsseltes Speichern eindeutig abgebildet wird.
                        Case Else

                            ' Meldet InvalidValue für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                            Return FileINI.Result.Save.InvalidValue

                    End Select

                    ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Speichern das Ergebnis einheitlich zurückgeben kann.
                    Dim _ValueNameBase64_ As String = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(_ValueItem_.Key))

                    ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Speichern das Ergebnis einheitlich zurückgeben kann.
                    Dim _TypeBase64_ As String = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(_TypeText_))

                    ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Speichern das Ergebnis einheitlich zurückgeben kann.
                    Dim _DataBase64_ As String = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(_DataText_))

                    ' Fügt den aktuellen Datensatz zur Rückgabe beim verschlüsselten Speichervorgang hinzu, damit die gefundene Information im Ergebnis enthalten ist.
                    _SerializedLines_.Add("V|" & _KeyPathBase64_ & "|" & _ValueNameBase64_ & "|" & _TypeBase64_ & "|" & _DataBase64_)

                Next

            Next

            ' Fasst die serialisierten Settings-Zeilen zusammen, damit der Text anschließend verschlüsselt oder gespeichert werden kann.
            Dim _SerializedText_ As String = String.Join(vbLf, _SerializedLines_.ToArray())

            ' Bereitet die UTF-8-Umwandlung vor, damit Textdaten eindeutig in Bytes überführt werden können.
            Dim _PlainBytes_ As Byte() = System.Text.Encoding.UTF8.GetBytes(_SerializedText_)

            ' Reserviert das Salzbyte-Array, damit die Schlüsselableitung für jede Verschlüsselung eigene Zufallsdaten erhält.
            Dim _Salt_ As Byte() = New Byte(15) {}

            ' Bereitet den Initialisierungsvektor vor, damit AES-CBC nicht mit einem festen Startblock arbeitet.
            Dim _IV_ As Byte() = New Byte(15) {}

            ' Erstellt Zufallszahlengenerator, damit die FileINI-Vorgang verschlüsseltes Speichern die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _RandomGenerator_ As New System.Security.Cryptography.RNGCryptoServiceProvider()

            ' Erzeugt einen zufälligen Salt, damit derselbe Klartext bei gleicher Eingabe nicht denselben RSEV1-Schlüsselstrom verwendet.
            _RandomGenerator_.GetBytes(_Salt_)

            ' Erzeugt einen zufälligen Initialisierungsvektor, damit die AES-Verschlüsselung jeden Container eindeutig startet.
            _RandomGenerator_.GetBytes(_IV_)

            ' Entsorgt Zufallszahlengenerator, damit verwaltete Ressourcen nach der Abfrage freigegeben werden.
            _RandomGenerator_.Dispose()

            ' Erstellt PBKDF2-Ableitungsobjekt, damit die FileINI-Vorgang verschlüsseltes Speichern die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _DeriveBytes_ As New System.Security.Cryptography.Rfc2898DeriveBytes(_EncryptionKey_, _Salt_, 10000)

            ' Übernimmt die abgeleitete schlüsselbytes für verschlüsselten Speichervorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _DerivedBytes_ As Byte() = _DeriveBytes_.GetBytes(64)

            ' Entsorgt PBKDF2-Schlüsselableitung, damit verwaltete Ressourcen nach der Abfrage freigegeben werden.
            _DeriveBytes_.Dispose()

            ' Bereitet den AES-Schlüsselbereich vor, damit die Schlüsselableitung die Verschlüsselungsbytes getrennt ablegen kann.
            Dim _AesKey_ As Byte() = New Byte(31) {}

            ' Bereitet den HMAC-Schlüsselbereich vor, damit die Signaturprüfung eigene Prüfschlüssel verwendet.
            Dim _HmacKey_ As Byte() = New Byte(31) {}

            ' Kopiert die erste Hälfte der abgeleiteten Schlüsselbytes in den AES-Schlüssel, damit die Nutzdaten verschlüsselt oder entschlüsselt werden können.
            System.Buffer.BlockCopy(_DerivedBytes_, 0, _AesKey_, 0, 32)

            ' Kopiert die zweite Hälfte der abgeleiteten Schlüsselbytes in den HMAC-Schlüssel, damit der Container geprüft werden kann.
            System.Buffer.BlockCopy(_DerivedBytes_, 32, _HmacKey_, 0, 32)

            ' Erstellt das Kryptografieobjekt, damit der RSEV1-Block verschlüsselt, entschlüsselt oder geprüft werden kann.
            Dim _Aes_ As System.Security.Cryptography.Aes = System.Security.Cryptography.Aes.Create()

            ' Initialisiert AES-Schlüssellänge, damit das Speichern des RSEV1-Containers vor der eigentlichen Abfrage einen eindeutigen Ausgangswert besitzt.
            _Aes_.KeySize = 256

            ' Initialisiert AES-Blockgröße, damit das Speichern des RSEV1-Containers vor der eigentlichen Abfrage einen eindeutigen Ausgangswert besitzt.
            _Aes_.BlockSize = 128

            ' Erstellt das Kryptografieobjekt, damit der RSEV1-Block verschlüsselt, entschlüsselt oder geprüft werden kann.
            _Aes_.Mode = System.Security.Cryptography.CipherMode.CBC

            ' Erstellt das Kryptografieobjekt, damit der RSEV1-Block verschlüsselt, entschlüsselt oder geprüft werden kann.
            _Aes_.Padding = System.Security.Cryptography.PaddingMode.PKCS7

            ' Setzt den AES-Schlüssel für die Verschlüsselung des RSEV1-Containers.
            _Aes_.Key = _AesKey_

            ' Setzt den Initialisierungsvektor für die Verschlüsselung des RSEV1-Containers.
            _Aes_.IV = _IV_

            ' Übernimmt die encryptor für verschlüsselten Speichervorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _Encryptor_ As System.Security.Cryptography.ICryptoTransform = _Aes_.CreateEncryptor()

            ' Erstellt Speicherstrom, damit die FileINI-Vorgang verschlüsseltes Speichern die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _MemoryStream_ As New System.IO.MemoryStream()

            ' Erstellt Kryptostream, damit die FileINI-Vorgang verschlüsseltes Speichern die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _CryptoStream_ As New System.Security.Cryptography.CryptoStream(_MemoryStream_, _Encryptor_, System.Security.Cryptography.CryptoStreamMode.Write)

            ' Schreibt die Klartextbytes in den CryptoStream, damit AES daraus den verschlüsselten Datenblock erzeugt.
            _CryptoStream_.Write(_PlainBytes_, 0, _PlainBytes_.Length)

            ' Schließt den letzten AES-Block ab, damit Padding und Ciphertext vollständig in den Speicherstream geschrieben werden.
            _CryptoStream_.FlushFinalBlock()

            ' Übernimmt die cipher bytes für verschlüsselten Speichervorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _CipherBytes_ As Byte() = _MemoryStream_.ToArray()

            ' Schließt Kryptostream, damit das zugehörige Handle nach dem Zugriff nicht im Prozess offen bleibt.
            _CryptoStream_.Close()

            ' Schließt Speicherstrom, damit das zugehörige Handle nach dem Zugriff nicht im Prozess offen bleibt.
            _MemoryStream_.Close()

            ' Entsorgt Encryptor, damit verwaltete Ressourcen nach der Abfrage freigegeben werden.
            _Encryptor_.Dispose()

            ' Entsorgt Aes, damit verwaltete Ressourcen nach der Abfrage freigegeben werden.
            _Aes_.Dispose()

            ' Bereitet den HMAC-Datenblock vor, damit Salt, IV und Ciphertext in derselben Reihenfolge signiert werden.
            Dim _HmacData_ As Byte() = New Byte(_Salt_.Length + _IV_.Length + _CipherBytes_.Length - 1) {}

            ' Kopiert den Salt in die HMAC-Prüfdaten, damit die Schlüsselableitung Bestandteil der Manipulationsprüfung ist.
            System.Buffer.BlockCopy(_Salt_, 0, _HmacData_, 0, _Salt_.Length)

            ' Kopiert den Initialisierungsvektor in die HMAC-Prüfdaten, damit auch der AES-Startwert gegen Manipulation geschützt ist.
            System.Buffer.BlockCopy(_IV_, 0, _HmacData_, _Salt_.Length, _IV_.Length)

            ' Kopiert den verschlüsselten Datenblock in die HMAC-Prüfdaten, damit Änderungen am Ciphertext erkannt werden.
            System.Buffer.BlockCopy(_CipherBytes_, 0, _HmacData_, _Salt_.Length + _IV_.Length, _CipherBytes_.Length)

            ' Erstellt die Prüfsumme, damit die FileINI-Vorgang verschlüsseltes Speichern die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _Hmac_ As New System.Security.Cryptography.HMACSHA256(_HmacKey_)

            ' Übernimmt die hmac bytes für verschlüsselten Speichervorgang, damit der INI-Datensatz fachlich ausgewertet werden kann.
            Dim _HmacBytes_ As Byte() = _Hmac_.ComputeHash(_HmacData_)

            ' Entsorgt Hmac, damit verwaltete Ressourcen nach der Abfrage freigegeben werden.
            _Hmac_.Dispose()

            ' Wandelt den gelesenen Wert in den benötigten Zieltyp um, damit die FileINI-Vorgang verschlüsseltes Speichern das Ergebnis einheitlich zurückgeben kann.
            Dim _EncryptedText_ As String = "RSEV1:" & System.Convert.ToBase64String(_Salt_) & ":" & System.Convert.ToBase64String(_IV_) & ":" & System.Convert.ToBase64String(_CipherBytes_) & ":" & System.Convert.ToBase64String(_HmacBytes_)

            ' Erstellt container settings, damit die FileINI-Vorgang verschlüsseltes Speichern die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _ContainerSettings_ As New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))(StringComparer.OrdinalIgnoreCase)

            ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
            _ContainerSettings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

            ' Erstellt verschlüsselt value, damit die FileINI-Vorgang verschlüsseltes Speichern die benötigten Arbeitsdaten getrennt sammeln kann.
            Dim _EncryptedValue_ As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)

            ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
            _EncryptedValue_("Data") = _EncryptedText_

            ' Speichert die Wertart als Text, damit der Wert später typgerecht rekonstruiert werden kann.
            _EncryptedValue_("Type") = "String"

            ' Legt den RSEV1-Container unter dem angegebenen Wertnamen im Root-Schlüssel ab.
            _ContainerSettings_("\")(_EncryptedValueName_.Trim()) = _EncryptedValue_

            ' Gibt das Speichern des RSEV1-Containers an den Aufrufer zurück.
            Return FileINI.[Save](_FilePath_, _ContainerSettings_)

        ' Meldet einen Fehler beim verschlüsselten Speichern, damit FileINI.Result.Save.Error statt einer Ausnahme zurückgegeben wird.
        Catch _Exception_ As System.Exception

            ' Meldet FileINI.Result.Save.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
            Return FileINI.Result.Save.Error

        End Try

    End Function

    ''' <summary>
    ''' Verschlüsselt einen serialisierten Settings-Text im RSEV1-Containerformat.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <param name="_EncryptedValueName_">Der Wertname, unter dem der verschlüsselte Settings-Block abgelegt oder gelesen wird.</param>
    ''' <param name="_EncryptionKey_">Der Schlüssel oder das Passwort, mit dem die Settings-Daten ver- oder entschlüsselt werden.</param>
    ''' <returns>Ein Ergebniswert aus FileINI.Result.Encrypt, der das Verschlüsseln der INI-Settings als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
    Public Shared Function [Encrypt](_FilePath_ As String, _EncryptedValueName_ As String, _EncryptionKey_ As String) As FileINI.Result.Encrypt

        ' Sichert den Aufbau des RSEV1-Containers ab, damit Verschlüsselungsfehler als Nothing gemeldet werden.
        Try

            ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
            If _FilePath_ Is Nothing = True OrElse _FilePath_.Trim() = String.Empty Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Encrypt.InvalidFilePath

            End If

            ' Bricht die verschlüsselte Verarbeitung ab, wenn Name oder Schlüssel fehlen, weil der RSEV1-Block dann nicht sicher gelesen oder geschrieben werden kann.
            If _EncryptedValueName_ Is Nothing = True OrElse _EncryptedValueName_.Trim() = String.Empty Then

                ' Meldet einen ungültigen Wertnamen für den verschlüsselten INI-Settings-Block.
                Return FileINI.Result.Encrypt.InvalidEncryptedValueName

            End If

            ' Bricht die verschlüsselte Verarbeitung ab, wenn Name oder Schlüssel fehlen, weil der RSEV1-Block dann nicht sicher gelesen oder geschrieben werden kann.
            If _EncryptionKey_ Is Nothing = True OrElse _EncryptionKey_ = String.Empty Then

                ' Meldet InvalidEncryptionKey für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Encrypt.InvalidEncryptionKey

            End If

            ' Lädt die vorhandene Settings-Struktur aus dem Speicherziel, damit die verschlüsselten Containerdaten daraus gelesen werden können.
            Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.[Load](_FilePath_)

            ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
            If _Settings_ Is Nothing = True Then

                ' Meldet LoadError für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Encrypt.LoadError

            End If

            ' Merkt das Ergebnis des Speichervorgangs, damit der Aufrufer Erfolg und Fehlerzustände unterscheiden kann.
            Dim _Result_ As FileINI.Result.Save = FileINI.SaveEncrypted(_FilePath_, _Settings_, _EncryptedValueName_, _EncryptionKey_)

            ' Erkennt einen fehlgeschlagenen Speichervorgang, damit verschlüsseltes Speichern nicht fälschlich als Erfolg gemeldet wird.
            If _Result_ <> FileINI.Result.Save.Success Then

                ' Meldet SaveError für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Encrypt.SaveError

            End If

            ' Meldet den erfolgreichen Abschluss beim Encrypt, damit der Aufrufer der Vorgang als erledigt auswerten kann.
            Return FileINI.Result.Encrypt.Success

        ' Meldet einen Fehler beim Encrypt, damit FileINI.Result.Encrypt.Error statt einer Ausnahme zurückgegeben wird.
        Catch _Exception_ As System.Exception

            ' Meldet FileINI.Result.Encrypt.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
            Return FileINI.Result.Encrypt.Error

        End Try

    End Function

    ''' <summary>
    ''' Entschlüsselt einen RSEV1-Container und gibt den ursprünglichen Settings-Text zurück.
    ''' </summary>
    ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
    ''' <param name="_EncryptedValueName_">Der Wertname, unter dem der verschlüsselte Settings-Block abgelegt oder gelesen wird.</param>
    ''' <param name="_EncryptionKey_">Der Schlüssel oder das Passwort, mit dem die Settings-Daten ver- oder entschlüsselt werden.</param>
    ''' <returns>Ein Ergebniswert aus FileINI.Result.Decrypt, der das Entschlüsseln der INI-Settings als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
    Public Shared Function [Decrypt](_FilePath_ As String, _EncryptedValueName_ As String, _EncryptionKey_ As String) As FileINI.Result.Decrypt

        ' Sichert das Entschlüsseln des RSEV1-Containers ab, damit ungültige Prüfsummen oder Schlüssel als Nothing gemeldet werden.
        Try

            ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
            If _FilePath_ Is Nothing = True OrElse _FilePath_.Trim() = String.Empty Then

                ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                Return FileINI.Result.Decrypt.InvalidFilePath

            End If

            ' Bricht die verschlüsselte Verarbeitung ab, wenn Name oder Schlüssel fehlen, weil der RSEV1-Block dann nicht sicher gelesen oder geschrieben werden kann.
            If _EncryptedValueName_ Is Nothing = True OrElse _EncryptedValueName_.Trim() = String.Empty Then

                ' Meldet einen ungültigen Wertnamen für den verschlüsselten INI-Settings-Block.
                Return FileINI.Result.Decrypt.InvalidEncryptedValueName

            End If

            ' Bricht die verschlüsselte Verarbeitung ab, wenn Name oder Schlüssel fehlen, weil der RSEV1-Block dann nicht sicher gelesen oder geschrieben werden kann.
            If _EncryptionKey_ Is Nothing = True OrElse _EncryptionKey_ = String.Empty Then

                ' Meldet InvalidEncryptionKey für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Decrypt.InvalidEncryptionKey

            End If

            ' Lädt die vorhandene Settings-Struktur aus dem Speicherziel, damit die verschlüsselten Containerdaten daraus gelesen werden können.
            Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.LoadEncrypted(_FilePath_, _EncryptedValueName_, _EncryptionKey_)

            ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
            If _Settings_ Is Nothing = True Then

                ' Meldet einen Fehler beim Laden des verschlüsselten INI-Settings-Blocks.
                Return FileINI.Result.Decrypt.LoadEncryptedError

            End If

            ' Initialisiert den Entschlüsselungsstatus, bevor der RSEV1-Container ausgewertet wird.
            Dim _Result_ As FileINI.Result.Save = FileINI.[Save](_FilePath_, _Settings_)

            ' Erkennt einen fehlgeschlagenen Speichervorgang, damit verschlüsseltes Speichern nicht fälschlich als Erfolg gemeldet wird.
            If _Result_ <> FileINI.Result.Save.Success Then

                ' Meldet SaveError für die INI-Dateioperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Result.Decrypt.SaveError

            End If

            ' Meldet den erfolgreichen Abschluss beim Decrypt, damit der Aufrufer der Vorgang als erledigt auswerten kann.
            Return FileINI.Result.Decrypt.Success

        ' Meldet einen Fehler beim Decrypt, damit FileINI.Result.Decrypt.Error statt einer Ausnahme zurückgegeben wird.
        Catch _Exception_ As System.Exception

            ' Meldet FileINI.Result.Decrypt.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
            Return FileINI.Result.Decrypt.Error

        End Try

    End Function

End Class