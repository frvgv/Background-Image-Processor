### Background-Image-Processor
Processador de imagens em background usando ASP.NET Core.

A API recebe várias imagens, cria um ID de trabalho, coloca esse job em uma fila interna, e um serviço em background consome essa fila para processar as imagens.
