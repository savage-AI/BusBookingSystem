Imports System
Imports System.IO
Imports System.Collections.Generic

Module BusBookingSystem

    Const TOTAL_SEATS As Integer = 40
    Const DATA_FILE As String = "bus_data.txt"

    Dim Seats As New List(Of Seat)

    ' ======================
    ' SEAT CLASS
    ' ======================
    Class Seat
        Public SeatNumber As Integer
        Public IsBooked As Boolean
        Public PassengerName As String
        Public GroupId As Integer
    End Class

    ' ======================
    ' MAIN PROGRAM
    ' ======================
    Sub Main()
        InitializeSeats()
        LoadFromFile()

        Dim choice As Integer = 0

        Do
            Console.Clear()
            Console.WriteLine("===== BUS BOOKING SYSTEM =====")
            Console.WriteLine("1. View Seats")
            Console.WriteLine("2. Book Single Seat")
            Console.WriteLine("3. Book Group Seats (Optimized)")
            Console.WriteLine("4. Cancel Single Booking")
            Console.WriteLine("5. Cancel Group Booking")
            Console.WriteLine("6. Exit")
            Console.Write("Enter choice: ")

            If Not Integer.TryParse(Console.ReadLine(), choice) Then
                Console.WriteLine("Invalid input. Enter numbers only.")
                Pause()
                Continue Do
            End If

            Select Case choice
                Case 1
                    ViewSeats()
                Case 2
                    BookSingleSeat()
                Case 3
                    BookGroupSeats()
                Case 4
                    CancelSingleSeat()
                Case 5
                    CancelGroupBooking()
                Case 6
                    SaveToFile()
                    Exit Do
                Case Else
                    Console.WriteLine("Invalid menu option.")
            End Select

            Pause()
        Loop
    End Sub

    ' ======================
    ' INITIALIZE SEATS
    ' ======================
    Sub InitializeSeats()
        Seats.Clear()
        For i As Integer = 1 To TOTAL_SEATS
            Dim s As New Seat()
            s.SeatNumber = i
            s.IsBooked = False
            s.PassengerName = ""
            s.GroupId = -1
            Seats.Add(s)
        Next
    End Sub

    ' ======================
    ' VIEW SEATS
    ' ======================
    Sub ViewSeats()
        Console.WriteLine(vbCrLf & "Seat Layout (X = Booked)")
        For Each s As Seat In Seats
            If s.IsBooked Then
                Console.Write("[X]")
            Else
                Console.Write("[" & s.SeatNumber & "]")
            End If

            If s.SeatNumber Mod 4 = 0 Then
                Console.WriteLine()
            End If
        Next
    End Sub

    ' ======================
    ' BOOK SINGLE SEAT
    ' ======================
    Sub BookSingleSeat()
        Console.Write("Enter seat number (1 - 40): ")

        Dim seatNo As Integer
        If Not Integer.TryParse(Console.ReadLine(), seatNo) Then
            Console.WriteLine("Invalid seat number.")
            Return
        End If

        If seatNo < 1 OrElse seatNo > TOTAL_SEATS Then
            Console.WriteLine("Seat number out of range.")
            Return
        End If

        Dim seat As Seat = Seats(seatNo - 1)

        If seat.IsBooked Then
            Console.WriteLine("Seat already booked.")
            Return
        End If

        Console.Write("Enter passenger name: ")
        Dim name As String = Console.ReadLine()

        If String.IsNullOrWhiteSpace(name) Then
            Console.WriteLine("Name cannot be empty.")
            Return
        End If

        seat.IsBooked = True
        seat.PassengerName = name
        seat.GroupId = -1

        Console.WriteLine("Seat booked successfully.")
    End Sub

    ' ======================
    ' GROUP BOOKING
    ' ======================
    Sub BookGroupSeats()
        Console.Write("Enter group size: ")

        Dim size As Integer
        If Not Integer.TryParse(Console.ReadLine(), size) Then
            Console.WriteLine("Invalid group size.")
            Return
        End If

        If size < 2 OrElse size > TOTAL_SEATS Then
            Console.WriteLine("Invalid group size.")
            Return
        End If

        Dim freeSeats As New List(Of Seat)
        For Each s As Seat In Seats
            If Not s.IsBooked Then freeSeats.Add(s)
        Next

        Dim allocated As List(Of Seat) = FindConsecutiveSeats(freeSeats, size)

        If allocated.Count = 0 Then
            Console.WriteLine("No consecutive seats available.")
            Return
        End If

        Console.Write("Enter group name: ")
        Dim gName As String = Console.ReadLine()

        Dim groupId As Integer = New Random().Next(1000, 9999)

        For Each s As Seat In allocated
            s.IsBooked = True
            s.PassengerName = gName
            s.GroupId = groupId
        Next

        Console.WriteLine("Group booking successful.")
        Console.Write("Seats booked: ")
        For Each s As Seat In allocated
            Console.Write(s.SeatNumber & " ")
        Next
        Console.WriteLine(vbCrLf & "Group ID: " & groupId)
    End Sub

    ' ======================
    ' SEAT OPTIMIZATION
    ' ======================
    Function FindConsecutiveSeats(list As List(Of Seat), size As Integer) As List(Of Seat)
        list.Sort(Function(a, b) a.SeatNumber.CompareTo(b.SeatNumber))

        For i As Integer = 0 To list.Count - size
            Dim temp As New List(Of Seat)
            temp.Add(list(i))

            For j As Integer = i + 1 To list.Count - 1
                If list(j).SeatNumber = list(j - 1).SeatNumber + 1 Then
                    temp.Add(list(j))
                    If temp.Count = size Then
                        Return temp
                    End If
                Else
                    Exit For
                End If
            Next
        Next

        Return New List(Of Seat)
    End Function

    ' ======================
    ' CANCEL SINGLE SEAT
    ' ======================
    Sub CancelSingleSeat()
        Console.Write("Enter seat number: ")

        Dim seatNo As Integer
        If Not Integer.TryParse(Console.ReadLine(), seatNo) Then
            Console.WriteLine("Invalid input.")
            Return
        End If

        If seatNo < 1 OrElse seatNo > TOTAL_SEATS Then
            Console.WriteLine("Seat number out of range.")
            Return
        End If

        Dim seat As Seat = Seats(seatNo - 1)

        If Not seat.IsBooked Then
            Console.WriteLine("Seat is not booked.")
            Return
        End If

        seat.IsBooked = False
        seat.PassengerName = ""
        seat.GroupId = -1

        Console.WriteLine("Booking cancelled.")
    End Sub

    ' ======================
    ' CANCEL GROUP BOOKING
    ' ======================
    Sub CancelGroupBooking()
        Console.Write("Enter Group ID: ")

        Dim gid As Integer
        If Not Integer.TryParse(Console.ReadLine(), gid) Then
            Console.WriteLine("Invalid Group ID.")
            Return
        End If

        Dim found As Boolean = False

        For Each s As Seat In Seats
            If s.GroupId = gid Then
                s.IsBooked = False
                s.PassengerName = ""
                s.GroupId = -1
                found = True
            End If
        Next

        If found Then
            Console.WriteLine("Group booking cancelled.")
        Else
            Console.WriteLine("Group ID not found.")
        End If
    End Sub

    ' ======================
    ' FILE STORAGE
    ' ======================
    Sub SaveToFile()
        Dim writer As New StreamWriter(DATA_FILE)
        For Each s As Seat In Seats
            writer.WriteLine(s.SeatNumber & "|" & s.IsBooked & "|" & s.PassengerName & "|" & s.GroupId)
        Next
        writer.Close()
    End Sub

    Sub LoadFromFile()
        If Not File.Exists(DATA_FILE) Then Return

        Dim lines() As String = File.ReadAllLines(DATA_FILE)
        For Each line As String In lines
            Dim p() As String = line.Split("|"c)
            Dim index As Integer = Convert.ToInt32(p(0)) - 1
            Seats(index).IsBooked = Convert.ToBoolean(p(1))
            Seats(index).PassengerName = p(2)
            Seats(index).GroupId = Convert.ToInt32(p(3))
        Next
    End Sub

    ' ======================
    ' PAUSE
    ' ======================
    Sub Pause()
        Console.WriteLine(vbCrLf & "Press Enter to continue...")
        Console.ReadLine()
    End Sub

End Module
