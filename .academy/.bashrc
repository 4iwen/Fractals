echo "${TOKEN}" > ~/.ACADEMY_GITLAB_ACCESS_TOKEN
mkdir -p /tmp/repos
git clone -b prod https://github.com/internetguru/academy.git /tmp/academy
/tmp/academy/academy \
  collect \
  --output-dir="/tmp/repos" \
  --namespace="${CI_PROJECT_NAMESPACE}/${CI_DEFAULT_BRANCH}/${CI_PROJECT_NAME}" \
  < ACADEMY_ASSIGN
#  < <( head -n 2 ACADEMY_ASSIGN )
