from openai import OpenAI

client = OpenAI()

response = client.response.create(
    input="In onne sentence, what is CS50",
    model = "gpt-5"
    )