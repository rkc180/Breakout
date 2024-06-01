#!/bin/bash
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
reportgenerator -reports:"BreakoutTests/**/coverage.cobertura.xml" -targetdir:"Report" -reporttypes:Html