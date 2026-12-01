"""Přegeneruje seznam souborů v UcimePython.pyproj (po přidání nové lekce/cvičení).
Použití: python Nastroje/gen_pyproj.py Python/UcimePython
"""
from pathlib import Path
import sys
koren = Path(sys.argv[1])
GUID = "{6A1E5C2B-3F4D-4E8A-9B71-2C5D8E0F1A37}"
compile_, content, folders = [], [], set()
for p in sorted(koren.rglob("*")):
    rel_p = p.relative_to(koren)
    if any(c in rel_p.parts for c in ("__pycache__", ".pytest_cache", ".venv", ".ruff_cache")) or p.is_dir():
        continue
    if p.suffix in (".pyproj", ".sln"):
        continue
    rel = str(rel_p).replace("/", "\\")
    (compile_ if p.suffix == ".py" else content).append(rel)
    if len(rel_p.parts) > 1:
        folders.add(rel_p.parts[0] + "\\")
def items(tag, xs): return "\n".join(f'    <{tag} Include="{x}" />' for x in xs)
xml = f'''<Project DefaultTargets="Build" xmlns="http://schemas.microsoft.com/developer/msbuild/2003" ToolsVersion="4.0">
  <!-- Projekt Visual Studia pro Python (workload "Python development").
       Spouštěcí soubor je main.py (F5). Jiný soubor spustíš: pravým na něj a Set as Startup File.
       Parametry příkazové řádky: Properties, záložka Debug, Script Arguments (viz JAK_ZACIT.md). -->
  <PropertyGroup>
    <Configuration Condition=" '$(Configuration)' == '' ">Debug</Configuration>
    <SchemaVersion>2.0</SchemaVersion>
    <ProjectGuid>{GUID}</ProjectGuid>
    <ProjectHome>.</ProjectHome>
    <StartupFile>main.py</StartupFile>
    <SearchPath>.</SearchPath>
    <WorkingDirectory>.</WorkingDirectory>
    <OutputPath>.</OutputPath>
    <Name>UcimePython</Name>
    <RootNamespace>UcimePython</RootNamespace>
    <LaunchProvider>Standard Python launcher</LaunchProvider>
    <CommandLineArguments />
    <EnableNativeCodeDebugging>False</EnableNativeCodeDebugging>
    <IsWindowsApplication>False</IsWindowsApplication>
    <TestFramework>pytest</TestFramework>
    <UnitTestPattern>test*.py</UnitTestPattern>
    <UnitTestRootDirectory>testy</UnitTestRootDirectory>
    <SuppressCollectPythonCloudServiceFiles>true</SuppressCollectPythonCloudServiceFiles>
  </PropertyGroup>
  <PropertyGroup Condition=" '$(Configuration)' == 'Debug' ">
    <DebugSymbols>true</DebugSymbols>
    <EnableUnmanagedDebugging>false</EnableUnmanagedDebugging>
  </PropertyGroup>
  <PropertyGroup Condition=" '$(Configuration)' == 'Release' ">
    <DebugSymbols>true</DebugSymbols>
    <EnableUnmanagedDebugging>false</EnableUnmanagedDebugging>
  </PropertyGroup>
  <ItemGroup>
{items("Folder", sorted(folders))}
  </ItemGroup>
  <ItemGroup>
{items("Compile", compile_)}
  </ItemGroup>
  <ItemGroup>
{items("Content", content)}
  </ItemGroup>
  <Import Project="$(MSBuildExtensionsPath32)\\Microsoft\\VisualStudio\\v$(VisualStudioVersion)\\Python Tools\\Microsoft.PythonTools.targets" />
</Project>
'''
(koren / "UcimePython.pyproj").write_bytes(("﻿" + xml.replace("\n", "\r\n")).encode("utf-8"))
print(len(compile_), len(content), sorted(folders))
