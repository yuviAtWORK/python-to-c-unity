
import sys #use some other script to instantiate these import modules, heavy on computation need to cache on another script. 
import ollama
import io
   # sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding= 'utf-8')
input_data = sys.stdin.read().strip()  #input from unity c#.
stream = ollama.chat(
            model ="gemma2",
            messages=[{'role':'user','content':input_data}],
            stream = True
        )
for chunk in stream:
    sys.stdout.write(chunk['message']['content'])
    sys.stdout.flush()
    

    