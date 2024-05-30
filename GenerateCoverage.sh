#!/bin/bash
if [ ! -d "tools" ]; then
    echo "ReportGenerator not installed, trying to install..."
    dotnet tool install dotnet-reportgenerator-globaltool --tool-path tools/ 
fi

# Remove previous test results if they exist
if [ -d "BreakoutTests/BreakoutIntegrationTests/TestResults" ]; then
  rm -r BreakoutTests/BreakoutIntegrationTests/TestResults
fi
if [ -d "BreakoutTests/BreakoutUnitTests/TestResults" ]; then
  rm -r BreakoutTests/BreakoutUnitTests/TestResults
fi

# Run tests and generate coverage report
dotnet test --settings runsettings.xml

# Generate report as html
tools/reportgenerator -reports:"../**/coverage.cobertura.xml" -targetdir:"Report" -reporttypes:Html