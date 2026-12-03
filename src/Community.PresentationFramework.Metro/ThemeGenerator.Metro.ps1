$themeColors=@("Light", "Dark", "HC", "System");

$currentDir = Get-Location
$fluentThemeDir = Get-Location

$styleFilesDir = Join-Path $fluentThemeDir "Styles"
$resouceFilesDir = Join-Path $fluentThemeDir "Resources"

foreach($themeColor in $themeColors)
{
    $outFilePath = Join-Path $fluentThemeDir "Themes\Metro.$themeColor.xaml"
    $themeColorFilePath = Join-Path $resouceFilesDir "Theme\$themeColor.xaml"
    if($themeColor -eq "System") {
        $outFilePath = Join-Path $fluentThemeDir "Themes\Metro.xaml"
    }
   
    [xml]$combinedXaml = '
    <!--=================================================================
        Licensed to the .NET Foundation under one or more agreements.
        The .NET Foundation licenses this file to you under the MIT license.
        See the LICENSE file in the project root for more information.
        
        THIS IS A GENERATED FILE. NO CHANGES SHOULD BE MADE HERE DIRECTLY.
        
        Use ThemeGenerator.Metro.ps1 file to generate this file.
        ==================================================================-->

        <ResourceDictionary 
            xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" 
            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" 
            xmlns:sys="clr-namespace:System;assembly=mscorlib" 
            xmlns:controls="clr-namespace:System.Windows.Controls;assembly=PresentationFramework" 
            xmlns:metrocontrols="clr-namespace:Metro.Controls"
            xmlns:system="clr-namespace:System;assembly=System.Runtime"
            xmlns:ui="clr-namespace:System.Windows.Documents;assembly=PresentationUI"
            xmlns:base="clr-namespace:System.Windows;assembly=WindowsBase"
            xmlns:local="clr-namespace:Metro.Extensions">
        </ResourceDictionary>'
                        
    foreach ($file in Get-ChildItem $resouceFilesDir -Filter "*.xaml") {
        if($file.BaseName -eq "Metro") {
            continue
        }
        [xml]$currentXaml = Get-Content $file.FullName -Encoding UTF8
        
        $combinedXaml.ResourceDictionary.InnerXml += $currentXaml.ResourceDictionary.InnerXml
    }
    
    if($themeColor -ne "System") {
        [xml]$themeColorXaml = Get-Content $themeColorFilePath -Encoding UTF8
        $combinedXaml.ResourceDictionary.InnerXml += $themeColorXaml.ResourceDictionary.InnerXml
    }
    
    foreach ($file in Get-ChildItem $styleFilesDir -Filter "*.xaml") {
        [xml]$currentXaml = Get-Content $file.FullName -Encoding UTF8
        $combinedXaml.ResourceDictionary.InnerXml += $currentXaml.ResourceDictionary.InnerXml
    }

    ([xml]$combinedXaml).Save($outFilePath)
}