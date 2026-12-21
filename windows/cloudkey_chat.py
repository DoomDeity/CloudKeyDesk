"""普通大模型的非流式对话示例。仅在调用 chat() 或显式使用 --send 时请求云端。
通过本机 ckrun.exe 原始变量模式运行。不要把密钥作为命令参数。
"""
import argparse
import http.client
import json
import os
from urllib.parse import urlsplit

SERVICES = {
    "kimi": ("MOONSHOT_API_KEY", "https://api.moonshot.cn/v1/chat/completions"),
    "deepseek": ("DEEPSEEK_API_KEY", "https://api.deepseek.com/chat/completions"),
    "glm": ("ZHIPUAI_API_KEY", "https://open.bigmodel.cn/api/paas/v4/chat/completions"),
    "minimax": ("MINIMAX_API_KEY", "https://api.minimax.cn/v1/chat/completions"),
    "mimo": ("MIMO_API_KEY", "https://api.xiaomimimo.com/v1/chat/completions"),
    "step": ("STEP_API_KEY", "https://api.stepfun.com/v1/chat/completions"),
    "iam-key": ("VOLCENGINE_API_KEY", "https://ark.cn-beijing.volces.com/api/v3/chat/completions"),
    "ark": ("ARK_API_KEY", "https://ark.cn-beijing.volces.com/api/v3/chat/completions"),
    "bailian": ("DASHSCOPE_API_KEY", "https://dashscope.aliyuncs.com/compatible-mode/v1/chat/completions"),
    "tokenhub": ("TOKENHUB_API_KEY", "https://tokenhub.tencentmaas.com/v1/chat/completions"),
    "qianfan": ("QIANFAN_API_KEY", "https://qianfan.baidubce.com/v2/chat/completions"),
    "spark": ("SPARK_API_PASSWORD", "https://spark-api-open.xf-yun.com/v1/chat/completions"),
    "siliconflow": ("SILICONFLOW_API_KEY", "https://api.siliconflow.cn/v1/chat/completions"),
    "modelscope": ("MODELSCOPE_API_TOKEN", "https://api-inference.modelscope.cn/v1/chat/completions"),
}


def chat(provider, model, text, timeout=90):
    """发送一条消息，返回助手文本。实际调用按平台规则计费。"""
    if provider not in SERVICES or not model.strip() or not text.strip():
        raise ValueError("请选择支持的普通 API 并传入模型 ID 和非空文本。")
    name, endpoint = SERVICES[provider]
    key = os.environ.get(name)
    if not key:
        raise RuntimeError("没有读取到所选平台的变量，请通过 ckrun 原始模式启动。")
    url = urlsplit(endpoint)
    payload = json.dumps({"model": model, "messages": [{"role": "user", "content": text}]},
                         ensure_ascii=False).encode("utf-8")
    conn = http.client.HTTPSConnection(url.hostname, timeout=timeout)
    try:
        conn.request("POST", url.path, body=payload,
                     headers={"Content-Type": "application/json", "Authorization": "Bearer " + key})
        response = conn.getresponse()
        if response.status != 200:
            raise RuntimeError("HTTP %s。请核对地域、密钥类型、模型授权、配额及协议。" % response.status)
        data = json.loads(response.read(8 * 1024 * 1024))
        output = data["choices"][0]["message"]["content"]
        if not isinstance(output, str):
            raise ValueError("回复不是文本。")
        return output
    except (KeyError, IndexError, ValueError, TypeError, OSError, http.client.HTTPException):
        raise RuntimeError("网络异常或回复格式不兼容，未输出原始返回内容。") from None
    finally:
        conn.close()


def main():
    parser = argparse.ArgumentParser(description="普通 API 试连。默认仅离线检查，不展示任何凭据。")
    parser.add_argument("provider", choices=SERVICES)
    parser.add_argument("model", nargs="?", help="控制台中可用的模型 ID")
    parser.add_argument("--send", action="store_true", help="实际发出一次对话请求，可能计费")
    args = parser.parse_args()
    name, endpoint = SERVICES[args.provider]
    if not os.environ.get(name):
        print("缺少对应平台变量，请先保存并通过 ckrun 原始模式启动。")
        return 1
    if not args.send:
        print("已读取变量，未联网。目标接口为", endpoint)
        return 0
    if not args.model:
        print("试连需传入已开通的模型 ID。")
        return 2
    try:
        reply = chat(args.provider, args.model, "请只回复 OK")
        print("调用成功，收到非空文本。" if reply.strip() else "请求成功，回复文本为空。")
        return 0 if reply.strip() else 3
    except (RuntimeError, ValueError) as error:
        print(error)
        return 4


if __name__ == "__main__":
    raise SystemExit(main())
