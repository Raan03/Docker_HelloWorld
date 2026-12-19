command in solution directory:
kubectl apply -f .\k8s\admin-user.yml
kubectl apply -f .\k8s\admin-user-cluster-role.yml
kubectl apply -f .\k8s\namespace.yml
kubectl apply -f .\k8s\persistence-volumes.yml
kubectl apply -f .\k8s\mssql-deployment.yml