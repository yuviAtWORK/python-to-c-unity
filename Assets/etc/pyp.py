import sys
import ollama
input_data = sys.stdin.read().strip()
stream = ollama.chat(
model ="gemma2",
messages=[{'role':'user','content':input_data}],
stream = True
)
for chunk in stream:
  print(chunk['message']['content'],flush=True)
  sys.stdout.flush()
