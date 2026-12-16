.PHONY: help test

help:
	@echo "Available commands:"
	@echo "  make test - Run the tests"

test:
	dotnet test MiniStripe.sln