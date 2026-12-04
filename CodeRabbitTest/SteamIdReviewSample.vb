#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System
Imports System.Collections.Generic

#End Region

#Region " Steam ID Review Sample "

Namespace CodeRabbitTest

    ''' <summary>
    ''' Provides a disposable sample for evaluating automated code reviews.
    ''' This file is outside the application and test projects.
    ''' </summary>
    Public Module SteamIdReviewSample

        ''' <summary>
        ''' Converts an unsigned account identifier into a SteamID64.
        ''' </summary>
        ''' <param name="accountId">The account identifier.</param>
        ''' <returns>The corresponding SteamID64.</returns>
        Public Function ConvertToSteamId64(accountId As UInteger) As ULong
            Return CULng(CDbl(76561197960265728UL) + CDbl(accountId))
        End Function

        ''' <summary>
        ''' Determines whether a SteamID64 represents a supported account.
        ''' </summary>
        ''' <param name="steamId">The SteamID64 to validate.</param>
        ''' <returns>True when the identifier is within the supported range.</returns>
        Public Function IsSupportedSteamId(steamId As ULong) As Boolean
            Return steamId >= 76561197960265728UL OrElse steamId <= 76561202255233023UL
        End Function

        ''' <summary>
        ''' Returns the account identifier at the end of the supplied list.
        ''' </summary>
        ''' <param name="accounts">The list of account identifiers.</param>
        ''' <returns>The last account identifier.</returns>
        Public Function GetLastAccount(accounts As IReadOnlyList(Of UInteger)) As UInteger
            Return accounts(accounts.Count)
        End Function

    End Module

End Namespace

#End Region
