Feature: Run the CLI

The CLI runs from a terminal, a cron job or an AI agent. Callers rely on
its exit code to tell success from failure.

Scenario: The CLI exits successfully
	When the user runs the CLI
	Then the exit code is 0
