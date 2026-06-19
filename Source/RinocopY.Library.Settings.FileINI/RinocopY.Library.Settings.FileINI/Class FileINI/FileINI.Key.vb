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
    ''' Bündelt Funktionen zum Verwalten von Schlüsselpfaden im jeweiligen Settings-Speicher.
    ''' </summary>
    Partial Public Class Key

        ''' <summary>
        ''' Erstellt einen Schlüssel unterhalb des angegebenen übergeordneten Schlüsselpfads.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <returns>Ein Ergebniswert aus FileINI.Key.Result.Create, der das Erstellen eines Schlüsselpfads als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
        Public Shared Function [Create](_FilePath_ As String, _INIKeyPath_ As String) As FileINI.Key.Result.Create

            ' Sichert das Anlegen des Schlüsselpfads ab, damit Create.Error bei unerwarteten Strukturfehlern zurückgegeben wird.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                    Return FileINI.Key.Result.Create.InvalidFilePath

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _INIKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return FileINI.Key.Result.Create.InvalidKeyPath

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

                ' Prüft den Zielordner vor dem Schreiben, damit eine fehlende Ordnerstruktur als definierter Fehler gemeldet wird.
                If System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(_CleanFilePath_)) = False Then

                    ' Meldet DirectoryNotFound für die Schlüsseloperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                    Return FileINI.Key.Result.Create.DirectoryNotFound

                End If

                ' Verhindert das Schreiben in eine schreibgeschützte Datei, damit vorhandene Settings nicht durch einen unzulässigen Schreibversuch beschädigt werden.
                If System.IO.File.Exists(_CleanFilePath_) = True AndAlso (System.IO.File.GetAttributes(_CleanFilePath_) And System.IO.FileAttributes.ReadOnly) = System.IO.FileAttributes.ReadOnly Then

                    ' Meldet einen schreibgeschützten Speicherort, weil die Datei nicht sicher geändert werden darf.
                    Return FileINI.Key.Result.Create.ReadOnly

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Erstellt eine leere Settings-Struktur, damit ein fehlender oder leerer Speicher mit gültigem Root-Aufbau geladen wird.
                    _Settings_ = New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))(StringComparer.OrdinalIgnoreCase)

                    ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
                    _Settings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                End If

                ' Erkennt einen bereits vorhandenen Schlüssel, damit der Vorgang keine vorhandene Settings-Struktur unbeabsichtigt überschreibt.
                If _Settings_.ContainsKey(_CleanKeyPath_) = True Then

                    ' Meldet einen bereits vorhandenen Eintrag, damit kein vorhandener Schlüssel oder Wert ungewollt erneut angelegt wird.
                    Return FileINI.Key.Result.Create.AlreadyExists

                End If

                ' Startet den schrittweisen Pfadaufbau am Root-Schlüssel, damit jedes folgende Segment kontrolliert angefügt werden kann.
                Dim _CreateKeyPath_ As String = "\"

                ' Prüft, ob ein echter Unterpfad statt des Root-Schlüssels verarbeitet wird, damit Root und Unterbereiche getrennt behandelt werden.
                If _CleanKeyPath_ <> "\" Then

                    ' Durchläuft die einzelnen Pfadsegmente, damit beim Erstellen auch fehlende Zwischenschlüssel angelegt werden.
                    For Each _KeyPart_ As String In _CleanKeyPath_.Trim("\"c).Split("\"c)

                        ' Überspringt leere Pfadsegmente, damit doppelte Backslashes keine künstlichen Zwischenschlüssel erzeugen.
                        If _KeyPart_ <> String.Empty Then

                            ' Erkennt den Start am Root-Schlüssel, damit das nächste Pfadsegment korrekt mit führendem Backslash angefügt wird.
                            If _CreateKeyPath_ = "\" Then

                                ' Normalisiert den anzulegenden Schlüsselpfad, damit derselbe INI-Bereich nicht unter abweichenden Schreibweisen entsteht.
                                _CreateKeyPath_ = "\" & _KeyPart_

                            ' Ergänzt den nächsten Pfadabschnitt, nachdem der erste Schlüsselteil bereits vorbereitet wurde.
                            Else

                                ' Initialisiert den anzulegenden Schlüsselpfad, damit die folgenden Pfadbestandteile schrittweise ergänzt werden können.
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

                ' Wertet den Speichervorgang aus, damit nur ein tatsächlich geschriebener Settings-Zustand als Erfolg gemeldet wird.
                If FileINI.Save(_CleanFilePath_, _Settings_) = FileINI.Result.Save.Success Then

                    ' Bestätigt das erfolgreiche Erstellen, nachdem die INI-Datei oder der Schlüsselpfad gespeichert wurde.
                    Return FileINI.Key.Result.Create.Success

                End If

                ' Meldet WriteError für die Schlüsseloperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Key.Result.Create.WriteError

            ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
            Catch _Exception_ As System.UnauthorizedAccessException

                ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
                Return FileINI.Key.Result.Create.AccessDenied

            ' Meldet Datei- oder Gerätefehler beim Erstellen über den passenden Fehlercode, damit der Aufrufer Schreibprobleme getrennt behandeln kann.
            Catch _Exception_ As System.IO.IOException

                ' Meldet WriteError für die Schlüsseloperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Key.Result.Create.WriteError

            ' Meldet FileINI.Key.Result.Create.Error, wenn der Schlüsselpfad wegen eines unerwarteten Fehlers nicht angelegt werden konnte.
            Catch _Exception_ As System.Exception

                ' Meldet FileINI.Key.Result.Create.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
                Return FileINI.Key.Result.Create.Error

            End Try

        End Function

        ''' <summary>
        ''' Entfernt den angegebenen Schlüsselpfad aus dem jeweiligen Settings-Speicher.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <returns>Ein Ergebniswert aus FileINI.Key.Result.Delete, der das Löschen eines Schlüsselpfads als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
        Public Shared Function [Delete](_FilePath_ As String, _INIKeyPath_ As String) As FileINI.Key.Result.Delete

            ' Sichert das Entfernen des Schlüsselpfads ab, damit Delete.Error bei unerwarteten Strukturfehlern zurückgegeben wird.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                    Return FileINI.Key.Result.Delete.InvalidFilePath

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _INIKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return FileINI.Key.Result.Delete.InvalidKeyPath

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
                    Return FileINI.Key.Result.Delete.FileNotFound

                End If

                ' Prüft das ReadOnly-Attribut der Datei, damit ein schreibgeschützter Speicherort nicht verändert wird.
                If (System.IO.File.GetAttributes(_CleanFilePath_) And System.IO.FileAttributes.ReadOnly) = System.IO.FileAttributes.ReadOnly Then

                    ' Meldet einen schreibgeschützten Speicherort, weil die Datei nicht sicher geändert werden darf.
                    Return FileINI.Key.Result.Delete.ReadOnly

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_ Is Nothing = True OrElse _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet einen fehlenden Eintrag, weil der angeforderte Schlüssel, Wert oder das Argument nicht vorhanden ist.
                    Return FileINI.Key.Result.Delete.NotFound

                End If

                ' Erkennt den Root-Schlüssel, damit Root und Unterpfade beim Lesen und Schreiben getrennt behandelt werden.
                If _CleanKeyPath_ = "\" Then

                    ' Meldet einen nicht leeren Schlüssel, damit vorhandene Unterdaten nicht unbeabsichtigt gelöscht werden.
                    Return FileINI.Key.Result.Delete.NotEmpty

                End If

                ' Prüft vorhandene Unterschlüssel, damit ein nicht leerer Schlüssel nicht unbeabsichtigt gelöscht wird.
                If FileINI.Key.GetSubKeyCount(_CleanFilePath_, _CleanKeyPath_).GetValueOrDefault(0) > 0 Then

                    ' Meldet einen nicht leeren Schlüssel, damit vorhandene Unterdaten nicht unbeabsichtigt gelöscht werden.
                    Return FileINI.Key.Result.Delete.NotEmpty

                End If

                ' Prüft vorhandene Werte, damit ein nicht leerer Schlüssel nicht unbeabsichtigt gelöscht wird.
                If FileINI.Value.GetValueCount(_CleanFilePath_, _CleanKeyPath_).GetValueOrDefault(0) > 0 Then

                    ' Meldet einen nicht leeren Schlüssel, damit vorhandene Unterdaten nicht unbeabsichtigt gelöscht werden.
                    Return FileINI.Key.Result.Delete.NotEmpty

                End If

                ' Entfernt den vorhandenen Eintrag, damit der Speicherzustand dem gewünschten Ergebnis entspricht.
                _Settings_.Remove(_CleanKeyPath_)

                ' Wertet den Speichervorgang aus, damit nur ein tatsächlich geschriebener Settings-Zustand als Erfolg gemeldet wird.
                If FileINI.Save(_CleanFilePath_, _Settings_) = FileINI.Result.Save.Success Then

                    ' Bestätigt das erfolgreiche Löschen, nachdem Datei, Schlüssel oder Wert aus der INI-Struktur entfernt wurde.
                    Return FileINI.Key.Result.Delete.Success

                End If

                ' Meldet WriteError für die Schlüsseloperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Key.Result.Delete.WriteError

            ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
            Catch _Exception_ As System.UnauthorizedAccessException

                ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
                Return FileINI.Key.Result.Delete.AccessDenied

            ' Meldet Datei- oder Gerätefehler beim Löschen über den passenden Fehlercode, damit der Aufrufer Dateisystemprobleme getrennt behandeln kann.
            Catch _Exception_ As System.IO.IOException

                ' Meldet WriteError für die Schlüsseloperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Key.Result.Delete.WriteError

            ' Meldet FileINI.Key.Result.Delete.Error, wenn der Schlüsselpfad wegen eines unerwarteten Fehlers nicht gelöscht werden konnte.
            Catch _Exception_ As System.Exception

                ' Meldet FileINI.Key.Result.Delete.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
                Return FileINI.Key.Result.Delete.Error

            End Try

        End Function

        ''' <summary>
        ''' Verarbeitet einen Schlüsselpfad im FileINI-Settings-Speicher.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <returns>Ein Ergebniswert aus FileINI.Key.Result.DeleteTree, der das Löschen eines Schlüsselpfads einschließlich seiner Unterbereiche als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
        Public Shared Function [DeleteTree](_FilePath_ As String, _INIKeyPath_ As String) As FileINI.Key.Result.DeleteTree

            ' Sichert das Entfernen des Schlüsselbaums ab, damit DeleteTree.Error bei unerwarteten Strukturfehlern zurückgegeben wird.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                    Return FileINI.Key.Result.DeleteTree.InvalidFilePath

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _INIKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return FileINI.Key.Result.DeleteTree.InvalidKeyPath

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
                    Return FileINI.Key.Result.DeleteTree.FileNotFound

                End If

                ' Prüft das ReadOnly-Attribut der Datei, damit ein schreibgeschützter Speicherort nicht verändert wird.
                If (System.IO.File.GetAttributes(_CleanFilePath_) And System.IO.FileAttributes.ReadOnly) = System.IO.FileAttributes.ReadOnly Then

                    ' Meldet einen schreibgeschützten Speicherort, weil die Datei nicht sicher geändert werden darf.
                    Return FileINI.Key.Result.DeleteTree.ReadOnly

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_ Is Nothing = True OrElse _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet einen fehlenden Eintrag, weil der angeforderte Schlüssel, Wert oder das Argument nicht vorhanden ist.
                    Return FileINI.Key.Result.DeleteTree.NotFound

                End If

                ' Erstellt die Löschliste, damit untergeordnete Schlüsselpfade vor dem Zielschlüssel entfernt werden.
                Dim _RemoveKeys_ As New List(Of String)

                ' Durchläuft alle vorhandenen Schlüsselpfade, damit nur Einträge außerhalb des zu löschenden Schlüsselbaums erhalten bleiben.
                For Each _KeyPath_ As String In _Settings_.Keys

                    ' Prüft Schlüsselpfad, damit Löschen des Schlüsselbaums nur mit dem erwarteten Datenzustand fortgesetzt wird.
                    If String.Equals(_KeyPath_, _CleanKeyPath_, StringComparison.OrdinalIgnoreCase) = True OrElse _KeyPath_.StartsWith(_CleanKeyPath_.TrimEnd("\"c) & "\", StringComparison.OrdinalIgnoreCase) = True Then

                        ' Prüft, ob ein Unterpfad statt des Root-Schlüssels vorliegt, damit übergeordnete Pfade korrekt gebildet werden.
                        If _KeyPath_ <> "\" Then

                            ' Fügt den aktuellen Datensatz zur Rückgabe von Löschen des Schlüsselbaums hinzu, damit der Aufrufer die gefundene Information erhält.
                            _RemoveKeys_.Add(_KeyPath_)

                        End If

                    End If

                Next

                ' Durchläuft die vorbereiteten Schlüsselpfade, damit untergeordnete Settings-Bereiche vor dem Zielschlüssel entfernt werden.
                For Each _RemoveKey_ As String In _RemoveKeys_

                    ' Entfernt den vorhandenen Eintrag, damit der Speicherzustand dem gewünschten Ergebnis entspricht.
                    _Settings_.Remove(_RemoveKey_)

                Next

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_.ContainsKey("\") = False Then

                    ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
                    _Settings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                End If

                ' Wertet den Speichervorgang aus, damit nur ein tatsächlich geschriebener Settings-Zustand als Erfolg gemeldet wird.
                If FileINI.Save(_CleanFilePath_, _Settings_) = FileINI.Result.Save.Success Then

                    ' Meldet den erfolgreichen Abschluss von Löschen des Schlüsselbaums, damit der Aufrufer den Vorgang als abgeschlossen behandeln kann.
                    Return FileINI.Key.Result.DeleteTree.Success

                End If

                ' Meldet WriteError für die Schlüsseloperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Key.Result.DeleteTree.WriteError

            ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
            Catch _Exception_ As System.UnauthorizedAccessException

                ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
                Return FileINI.Key.Result.DeleteTree.AccessDenied

            ' Meldet Datei- oder Gerätefehler beim Speichern nach dem Schlüsselbaum-Löschen, damit der Aufrufer Schreibprobleme getrennt behandeln kann.
            Catch _Exception_ As System.IO.IOException

                ' Meldet WriteError für die Schlüsseloperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Key.Result.DeleteTree.WriteError

            ' Meldet FileINI.Key.Result.DeleteTree.Error, wenn der Schlüsselbaum wegen eines unerwarteten Fehlers nicht gelöscht werden konnte.
            Catch _Exception_ As System.Exception

                ' Meldet FileINI.Key.Result.DeleteTree.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
                Return FileINI.Key.Result.DeleteTree.Error

            End Try

        End Function

        ''' <summary>
        ''' Prüft, ob der angegebene Schlüsselpfad im jeweiligen Settings-Speicher vorhanden ist.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <returns>Ein Ergebniswert aus FileINI.Key.Result.Exists, der die Existenzprüfung eines Schlüsselpfads als Erfolg, Eingabefehler oder Fehlerfall beschreibt.</returns>
        Public Shared Function [Exists](_FilePath_ As String, _INIKeyPath_ As String) As FileINI.Key.Result.Exists

            ' Sichert die Schlüsselpfadprüfung ab, damit Exists.Error bei unerwarteten Lesefehlern zurückgegeben wird.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
                    Return FileINI.Key.Result.Exists.InvalidFilePath

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _INIKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return FileINI.Key.Result.Exists.InvalidKeyPath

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
                    Return FileINI.Key.Result.Exists.FileNotFound

                End If

                ' Lädt den vorhandenen Settings-Zustand, damit der Vorgang auf den aktuellen Datenbestand angewendet werden kann.
                Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))) = FileINI.Load(_CleanFilePath_)

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet FileINI.Key.Result.Exists.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
                    Return FileINI.Key.Result.Exists.Error

                End If

                ' Erkennt einen bereits vorhandenen Schlüssel, damit der Vorgang keine vorhandene Settings-Struktur unbeabsichtigt überschreibt.
                If _Settings_.ContainsKey(_CleanKeyPath_) = True Then

                    ' Meldet einen vorhandenen Eintrag, damit der Aufrufer den gefundenen Zustand eindeutig auswerten kann.
                    Return FileINI.Key.Result.Exists.Exists

                End If

                ' Bildet das Präfix für untergeordnete Schlüsselpfade, damit direkte Kindschlüssel zuverlässig erkannt werden.
                Dim _Prefix_ As String = If(_CleanKeyPath_ = "\", "\", _CleanKeyPath_.TrimEnd("\"c) & "\")

                ' Durchläuft die bekannten Schlüsselpfade, damit der gesuchte Schlüssel zuverlässig erkannt werden kann.
                For Each _KeyPath_ As String In _Settings_.Keys

                    ' Prüft Schlüsselpfad, damit erkennen nur mit dem erwarteten Datenzustand fortgesetzt wird.
                    If _KeyPath_.StartsWith(_Prefix_, StringComparison.OrdinalIgnoreCase) = True Then

                        ' Meldet einen vorhandenen Eintrag, damit der Aufrufer den gefundenen Zustand eindeutig auswerten kann.
                        Return FileINI.Key.Result.Exists.Exists

                    End If

                Next

                ' Meldet einen nicht vorhandenen Eintrag, damit der Aufrufer den fehlenden Zustand eindeutig auswerten kann.
                Return FileINI.Key.Result.Exists.NotExists

            ' Behandelt verweigerten Zugriff, damit der Aufrufer einen AccessDenied-Zustand statt einer ungefangenen Ausnahme erhält.
            Catch _Exception_ As System.UnauthorizedAccessException

                ' Meldet verweigerten Zugriff, weil Windows den Lese- oder Schreibzugriff auf das Speicherziel blockiert.
                Return FileINI.Key.Result.Exists.AccessDenied

            ' Meldet unerwartete Datei- oder INI-Fehler über den passenden Fehlercode, damit der Aufrufer keinen Ausnahmeabbruch behandeln muss.
            Catch _Exception_ As System.IO.IOException

                ' Meldet ReadError für die Schlüsseloperation, damit der Aufrufer diesen konkreten Fehlerpfad getrennt behandeln kann.
                Return FileINI.Key.Result.Exists.ReadError

            ' Meldet FileINI.Key.Result.Exists.Error, wenn die Schlüsselprüfung wegen eines unerwarteten Fehlers nicht abgeschlossen werden konnte.
            Catch _Exception_ As System.Exception

                ' Meldet FileINI.Key.Result.Exists.Error, damit der Aufrufer den fehlgeschlagenen INI-Vorgang eindeutig erkennt.
                Return FileINI.Key.Result.Exists.Error

            End Try

        End Function

        ''' <summary>
        ''' Gibt die Namen der direkt untergeordneten Schlüssel zurück.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <returns>Die ermittelten Unterschlüsselnamen oder Nothing, wenn die Schlüsselstruktur nicht gelesen werden konnte.</returns>
        Public Shared Function [GetSubKeyNames](_FilePath_ As String, _INIKeyPath_ As String) As List(Of String)

            ' Meldet eine nicht lesbare Schlüsselstruktur als Nothing, wenn die Unterschlüsselnamen nicht ermittelt werden können.
            Try

                ' Bricht ab, wenn kein Dateipfad übergeben wurde, weil ohne Ziel-Datei kein Datei-Speicher verarbeitet werden kann.
                If _FilePath_ Is Nothing = True OrElse _INIKeyPath_ Is Nothing = True Then

                    ' Meldet eine nicht ermittelbare Unterschlüsselliste, damit der Aufrufer Lesefehler von einer leeren Liste unterscheiden kann.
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

                    ' Meldet eine nicht ermittelbare Unterschlüsselliste, damit der Aufrufer Lesefehler von einer leeren Liste unterscheiden kann.
                    Return Nothing

                End If

                ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Setzt Has Child Key auf False, damit der ermittelte Zustand im weiteren Ablauf eindeutig ausgewertet werden kann.
                    Dim _HasChildKey_ As Boolean = False

                    ' Bildet das Präfix für untergeordnete Schlüsselpfade, damit direkte Kindschlüssel zuverlässig erkannt werden.
                    Dim _CheckPrefix_ As String = If(_CleanKeyPath_ = "\", "\", _CleanKeyPath_.TrimEnd("\"c) & "\")

                    ' Durchläuft alle gespeicherten Schlüsselpfade, damit die direkten Unterschlüssel des Zielpfads ermittelt werden können.
                    For Each _KeyPath_ As String In _Settings_.Keys

                        ' Prüft Schlüsselpfad, damit Lesen der Unterschlüsselnamen nur mit dem erwarteten Datenzustand fortgesetzt wird.
                        If _KeyPath_.StartsWith(_CheckPrefix_, StringComparison.OrdinalIgnoreCase) = True Then

                            ' Setzt Has Child Key auf True, damit der ermittelte Zustand im weiteren Ablauf eindeutig ausgewertet werden kann.
                            _HasChildKey_ = True

                            ' Verlässt den aktuellen Ablauf, weil das Ergebnis oder die Aufräumaktion an dieser Stelle bereits feststeht.
                            Exit For

                        End If

                    Next

                    ' Prüft Has Child Key, damit Lesen der Unterschlüsselnamen nur mit dem erwarteten Datenzustand fortgesetzt wird.
                    If _HasChildKey_ = False Then

                        ' Meldet eine nicht ermittelbare Unterschlüsselliste, damit der Aufrufer Lesefehler von einer leeren Liste unterscheiden kann.
                        Return Nothing

                    End If

                End If

                ' Legt die Unterschlüsselnamenliste an, damit GetSubKeyNames die gefundenen Unterschlüssel gesammelt zurückgeben kann.
                Dim _SubKeyNames_ As New List(Of String)

                ' Bildet das Präfix für untergeordnete Schlüsselpfade, damit direkte Kindschlüssel zuverlässig erkannt werden.
                Dim _Prefix_ As String = If(_CleanKeyPath_ = "\", "\", _CleanKeyPath_.TrimEnd("\"c) & "\")

                ' Durchläuft die gespeicherten Schlüsselpfade, damit die Anzahl der direkten Unterschlüssel gezählt werden kann.
                For Each _KeyPath_ As String In _Settings_.Keys

                    ' Prüft Schlüsselpfad, damit Schlüssel nur mit dem erwarteten Datenzustand fortgesetzt wird.
                    If String.Equals(_KeyPath_, _CleanKeyPath_, StringComparison.OrdinalIgnoreCase) = False AndAlso _KeyPath_.StartsWith(_Prefix_, StringComparison.OrdinalIgnoreCase) = True Then

                        ' Trennt den Restpfad hinter dem bekannten Präfix ab, damit nur direkte Unterschlüssel gemeldet werden.
                        Dim _Rest_ As String = _KeyPath_.Substring(_Prefix_.Length)

                        ' Wertet den fehlenden Zustand aus, damit der Aufrufer ein eindeutiges NotExists- oder NotFound-Ergebnis erhält.
                        If _Rest_.Contains("\") = False AndAlso _Rest_ <> String.Empty AndAlso _SubKeyNames_.Contains(_Rest_) = False Then

                            ' Fügt den aktuellen Datensatz zur Rückgabe des Schlüssels hinzu, damit der Aufrufer die gefundene Information erhält.
                            _SubKeyNames_.Add(_Rest_)

                        End If

                    End If

                Next

                ' Gibt die gefundenen Unterschlüsselnamen an den Aufrufer zurück.
                Return _SubKeyNames_

            ' Fängt Lesefehler beim Auswerten des Schlüsselpfads ab, damit ein nicht ermittelbares Ergebnis als Nothing gemeldet wird.
            Catch _Exception_ As System.Exception

                ' Meldet eine nicht ermittelbare Schlüsselanzahl, damit der Aufrufer Lesefehler von einem gültigen Zählergebnis unterscheiden kann.
                Return Nothing

            End Try

        End Function

        ''' <summary>
        ''' Gibt die Anzahl der direkt untergeordneten Schlüssel zurück.
        ''' </summary>
        ''' <param name="_FilePath_">Der vollständige Dateipfad der Einstellungsdatei, aus der gelesen oder in die geschrieben werden soll.</param>
        ''' <param name="_INIKeyPath_">Der INI-Schlüsselpfad, der innerhalb der Settings-Datei verarbeitet werden soll.</param>
        ''' <returns>Die Anzahl der direkt untergeordneten Schlüssel oder Nothing, wenn die Schlüsselstruktur nicht gelesen werden konnte.</returns>
        Public Shared Function [GetSubKeyCount](_FilePath_ As String, _INIKeyPath_ As String) As Integer?

            ' Meldet eine nicht zählbare Unterschlüsselliste als Nothing, damit der Aufrufer Lesefehler von einer gültigen Anzahl unterscheiden kann.
            Try

                ' Bereitet Unterschlüsselnamen vor, damit der Wert im weiteren Ablauf mehrfach geprüft oder geschlossen werden kann.
                Dim _SubKeyNames_ As List(Of String) = FileINI.Key.GetSubKeyNames(_FilePath_, _INIKeyPath_)

                ' Prüft, ob die Unterschlüsselnamenliste fehlt, damit der Vorgang ohne ungültigen Objektzugriff beendet wird.
                If _SubKeyNames_ Is Nothing = True Then

                    ' Meldet eine nicht ermittelbare Schlüsselanzahl, damit der Aufrufer Lesefehler von einem gültigen Zählergebnis unterscheiden kann.
                    Return Nothing

                End If

                ' Gibt Unterschlüsselnamen aus der Eigenschaft Count zurück, damit Schlüssel den tatsächlich gelesenen Wert liefert.
                Return _SubKeyNames_.Count

            ' Fängt Lesefehler beim Auswerten des Schlüsselpfads ab, damit ein nicht ermittelbares Ergebnis als Nothing gemeldet wird.
            Catch _Exception_ As System.Exception

                ' Meldet eine nicht ermittelbare Schlüsselanzahl, damit der Aufrufer Lesefehler von einem gültigen Zählergebnis unterscheiden kann.
                Return Nothing

            End Try

        End Function

    End Class

End Class