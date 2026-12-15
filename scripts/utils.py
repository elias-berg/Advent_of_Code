import sys

# Helper function to continually prompt the user for a value until they
# enter something within the list of options.
def getInput(prompt, options):
  value = input(prompt)
  if value != "quit":
    while value not in list(map(str, options)):
      value = input(prompt)
      if value == "quit":
        sys.exit(0)
  if value == "quit":
    sys.exit(0)
  
  return value