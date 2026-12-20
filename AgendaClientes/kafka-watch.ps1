$container = "agendaclientes-kafka"
$topic = "agenda.eventos"

# 1. Garante que o container está rodando
docker compose up -d

# 2. Cria o tópico se ainda não existir (ignora erro se já existir)
docker exec -it $container /opt/kafka/bin/kafka-topics.sh `
  --bootstrap-server localhost:9092 `
  --create --if-not-exists --topic $topic --partitions 1 --replication-factor 1

# 3. Abre o consumer escutando novas mensagens (sem o aviso --property)
docker exec -it $container /opt/kafka/bin/kafka-console-consumer.sh `
  --bootstrap-server localhost:9092 `
  --topic $topic `
  --from-beginning `
  --formatter-property print.key=true