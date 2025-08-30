Imports LAGE
Imports SFML.Window
Imports System
Imports System.Collections.Generic
Imports System.IO
Imports LAGE.LAGE
Imports SFML.Graphics

Public Class DemoGame
    Private engine As Engine
    Private showMinimap As Boolean = True
    Private showHelp As Boolean = True
    Private gameTime As Single = 0.0F
    Private exitReached As Boolean = False
    Private playerHealth As Integer = 100
    Private collectedItems As Integer = 0
    Private totalItems As Integer = 3
    
    

    Private ReadOnly helpText As String = "WASD: Movement" & Environment.NewLine &
                                        "M: Toggle Minimap" & Environment.NewLine &
                                        "H: Toggle Help" & Environment.NewLine &
                                        "ESC: Exit"

    Public Sub New()
        engine = New Engine("config.cfg")
        
        ' Подписываемся на события движка
        AddHandler engine.OnInitialize, AddressOf Engine_Initialize
        AddHandler engine.OnUpdate, AddressOf Engine_Update
        AddHandler engine.OnRender, AddressOf Engine_Draw
        AddHandler engine.Screen.KeyPressed, AddressOf OnKeyPressed
        AddHandler engine.Screen.Closed, AddressOf OnClosed
    End Sub

    Public Sub Run()
        engine.Run()
    End Sub

    Private Sub Engine_Initialize(sender As Object, e As EventArgs)
        Console.WriteLine("LAGE Engine Demo initialized!")
        Console.WriteLine("Find the exit (X) and collect all items (@)")
    End Sub

    Private Sub Engine_Update(sender As Object, e As EventArgs)
        gameTime += 0.016F
        
        Dim playerPos = engine.Player.GetPosition()
        Dim mapX As Integer = CInt(Math.Floor(playerPos.x))
        Dim mapY As Integer = CInt(Math.Floor(playerPos.y))
        
        If engine.Map.GetTile(mapX, mapY) = "X"c AndAlso Not exitReached Then
            exitReached = True
            Console.WriteLine("Exit reached! Game completed in " & gameTime.ToString("0.0") & " seconds!")
        End If
        
        If engine.Map.GetTile(mapX, mapY) = "@"c Then
            collectedItems += 1
            Console.WriteLine("Item collected! " & collectedItems & "/" & totalItems)
            
            If collectedItems >= totalItems Then
                Console.WriteLine("All items collected! Find the exit (X)")
            End If
            
            ' Удаляем собранный предмет с карты
            'engine.Map.GetTile(mapX, mapY, " "c)
        End If
    End Sub

    Private Sub Engine_Draw(sender As Object, e As EventArgs)
        If showMinimap Then
            DrawMinimap()
        End If
        
        DrawHUD()
        
        If showHelp Then
            DrawHelp()
        End If
        
        If exitReached And collectedItems >= totalItems Then
            DrawGameComplete()
        End If
    End Sub

    Private Sub DrawMinimap()
        Dim cellSize As Integer = 4
        Dim offsetX As Integer = 5
        Dim offsetY As Integer = 5
        
        For y As Integer = 0 To engine.Map.GetHeight() - 1
            For x As Integer = 0 To engine.Map.GetWidth() - 1
                Dim tile As Char = engine.Map.GetTile(x, y)
                Dim color As UInteger = &HFF000000UI
                
                Select Case tile
                    Case "#"c : color = &HFFFFFFFFUI
                    Case "@"c : color = &HFFFFFF00UI
                    Case "X"c : color = &HFFFF0000UI
                    Case Else : color = &HFF333333UI
                End Select
                
                For i As Integer = 0 To cellSize - 1
                    For j As Integer = 0 To cellSize - 1
                        engine.Screen.SetPixel(offsetX + x * cellSize + i, offsetY + y * cellSize + j, color)
                    Next
                Next
            Next
        Next
        
        Dim playerX As Integer = CInt(engine.Player.GetPosition().x * cellSize) + offsetX
        Dim playerY As Integer = CInt(engine.Player.GetPosition().y * cellSize) + offsetY
        
        For i As Integer = -2 To 2
            For j As Integer = -2 To 2
                If Math.Abs(i) + Math.Abs(j) < 4 Then
                    engine.Screen.SetPixel(playerX + i, playerY + j, &HFF00FF00UI)
                End If
            Next
        Next
        
        Dim dirX As Integer = CInt(engine.Player.GetDirection().x * 5)
        Dim dirY As Integer = CInt(engine.Player.GetDirection().y * 5)
        
        For i As Integer = 1 To 5
            Dim drawX As Integer = playerX + CInt(i * dirX / 5)
            Dim drawY As Integer = playerY + CInt(i * dirY / 5)
            engine.Screen.SetPixel(drawX, drawY, &HFF00FFFFUI)
        Next
    End Sub

    Private Sub DrawHUD()
        Dim screenWidth As Integer = engine.Screen.GetWidth()
        Dim screenHeight As Integer = engine.Screen.GetHeight()
        
        Dim healthBarWidth As Integer = 100
        Dim healthBarHeight As Integer = 5
        Dim healthBarX As Integer = screenWidth - healthBarWidth - 10
        Dim healthBarY As Integer = 10
        
        For x As Integer = 0 To healthBarWidth - 1
            For y As Integer = 0 To healthBarHeight - 1
                Dim color As UInteger = &HFF00FF00UI
                If x > playerHealth Then color = &HFFFF0000UI
                engine.Screen.SetPixel(healthBarX + x, healthBarY + y, color)
            Next
        Next
       
        
        BitmapFont.DrawText(engine.Screen, screenWidth - 140, 25, "Items: " & collectedItems & "/" & totalItems, &HFFFFFF00UI)
        BitmapFont.DrawText(engine.Screen, screenWidth - 320, 55, "X: " & engine.Player.GetPosition().x & " Y: " & engine.Player.GetPosition().y, &HFFFFFF00UI)
        BitmapFont.DrawText(engine.Screen, 10, screenHeight - 20, "Time: " & gameTime.ToString("0.0") & "s", &HFFFFFFFFUI)
    End Sub

    Private Sub DrawHelp()
        Dim lines As String() = helpText.Split(New String() {Environment.NewLine}, StringSplitOptions.None)
        
        For i As Integer = 0 To lines.Length - 1
            BitmapFont.DrawText(engine.Screen, 10, engine.Screen.GetHeight() - 100 + i * 20, lines(i), &HFF8888FFUI)
        Next
    End Sub

    Private Sub DrawGameComplete()
        Dim screenWidth As Integer = engine.Screen.GetWidth()
        Dim screenHeight As Integer = engine.Screen.GetHeight()
        Dim lastTime As String = gameTime.ToString("0.0")
        
        BitmapFont.DrawText(engine.Screen, screenWidth \ 2 - 50, screenHeight \ 2 - 40, "GAME COMPLETE!", &HFF00FF00UI)
        BitmapFont.DrawText(engine.Screen, screenWidth \ 2 - 40, screenHeight \ 2, "Time: " & lastTime & " seconds", &HFFFFFF00UI)
        BitmapFont.DrawText(engine.Screen, screenWidth \ 2 - 40, screenHeight \ 2 + 20, "Items: " & collectedItems & "/" & totalItems, &HFFFFFF00UI)
    End Sub

    

    Private Sub OnKeyPressed(sender As Object, e As KeyEventArgs)
        Select Case e.Code
            Case Keyboard.Key.M : showMinimap = Not showMinimap
            Case Keyboard.Key.H : showHelp = Not showHelp
        End Select
    End Sub

    Private Sub OnClosed(sender As Object, e As EventArgs)
        Environment.Exit(0)
    End Sub
End Class

Module Program
    Sub Main()
        If Not File.Exists("config.cfg") Then CreateDefaultConfig()
        If Not File.Exists("map.txt") Then CreateDemoMap()
        
        Dim game As New DemoGame()
        game.Run()
    End Sub

    Private Sub CreateDefaultConfig()
        Dim configLines As String() = {
            "screen_width=1280", "screen_height=720", "window_title=LAGE Engine Demo",
            "map_file=map.txt", "player_start_x=2", "player_start_y=2",
            "player_start_dir=0.0", "player_fov=1.0472", "player_view_distance=15.0"
        }
        File.WriteAllLines("config.cfg", configLines)
    End Sub

    Private Sub CreateDemoMap()
        Dim mapLines As String() = {
            "################", "#@#    #       #", "# # #### ###   #",
            "# #    #   #   #", "# #### # ### ###", "#    # # #     #",
            "#### # # # #####", "#@#    # #    @#", "# ###### #######",
            "#    #   #     #", "###### ### # # #", "#      #   # # #",
            "# ######## # # #", "#    #     #   #", "# #### ### #####",
            "#X#            #", "################"
        }
        File.WriteAllLines("map.txt", mapLines)
    End Sub
End Module