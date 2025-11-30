* `JobStatus`: Refere-se ao estado global do Job de processamento de imagens como um
     todo (o Aggregate Root). Ele indica o progresso do trabalho completo.
       * Ex: O Job pode estar Processing enquanto várias JobImages estão sendo processadas.
         O Job pode atingir Completed mesmo que algumas JobImages tenham Failed (devido à
         decisão de "Partial Completion").

   * `ImageStatus`: Refere-se ao estado individual de uma única imagem dentro de um job (a
     entidade JobImage). Ele descreve o progresso ou o resultado do processamento daquela
     imagem específica.
       * Ex: Uma JobImage pode estar Processing enquanto o Job pai também está Processing.
         Uma JobImage pode ser Failed sem que o Job inteiro seja Failed.