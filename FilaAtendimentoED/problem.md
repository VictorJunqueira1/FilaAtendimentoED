## V06 — Fila de atendimento

### Etapa 1

Implemente `simula(eventos)` para o painel de senhas de uma clínica. `eventos` é uma lista com:

- `("C", nome)` — cliente entra na fila
- `("A",)` — o guichê atende o próximo

Devolva `(atendidos_na_ordem, fila_restante)`.

Atender com a fila vazia deve levantar `IndexError` (o contrato do Checkpoint 2).

```python
simula([("C","ana"), ("C","bia"), ("A",), ("C","caio"), ("A",)])
# → (["ana", "bia"], ["caio"])

simula([])
# → ([], [])

simula([("A",)])
# → IndexError
```

### Etapa 2

Novo evento: `("R", k)` — uma falha no sistema exige reverter a ordem dos `k` clientes mais antigos da fila (os `k` da frente ficam em ordem inversa entre si;
os demais mantêm a ordem e continuam atrás deles). A fila não anda para trás.