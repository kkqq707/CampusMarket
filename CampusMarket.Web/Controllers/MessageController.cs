using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Data;
using CampusMarket.Web.Models;
using CampusMarket.Web.ViewModels;

namespace CampusMarket.Web.Controllers
{
    /// <summary>
    /// 消息控制器 — 私信列表、聊天页面、发送消息
    /// </summary>
    [Authorize]
    public class MessageController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MessageController> _logger;

        public MessageController(ApplicationDbContext context, ILogger<MessageController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// 获取当前登录用户ID
        /// </summary>
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdClaim!);
        }

        /// <summary>
        /// 检查当前用户是否被封禁
        /// </summary>
        private async Task<bool> IsCurrentUserBlockedAsync()
        {
            var userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);
            return user?.IsBlocked ?? false;
        }

        // ================================================================
        // GET: /Message/Inbox
        // 兼容旧链接，重定向到消息列表
        // ================================================================
        [HttpGet]
        public IActionResult Inbox()
        {
            return RedirectToAction(nameof(Index));
        }

        // ================================================================
        // GET: /Message  /Message/Index
        // 消息列表（会话列表）
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUserId = GetCurrentUserId();

            // 查询当前用户参与的所有消息
            var allMessages = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Include(m => m.Product)
                .Where(m => m.SenderId == currentUserId || m.ReceiverId == currentUserId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            // 按对方用户 + 商品分组，构建会话列表
            var sessionDict = new Dictionary<string, ChatSessionViewModel>();

            foreach (var msg in allMessages)
            {
                // 确定对方用户
                var isSender = msg.SenderId == currentUserId;
                var otherUserId = isSender ? msg.ReceiverId : msg.SenderId;
                var otherUserName = isSender ? msg.Receiver.UserName : msg.Sender.UserName;

                // 使用对方用户ID + 商品ID 作为分组键
                var key = $"{otherUserId}_{msg.ProductId ?? 0}";

                if (!sessionDict.ContainsKey(key))
                {
                    sessionDict[key] = new ChatSessionViewModel
                    {
                        OtherUserId = otherUserId,
                        OtherUserName = otherUserName,
                        ProductId = msg.ProductId,
                        ProductTitle = msg.Product?.Title,
                        LastMessage = msg.Content,
                        LastMessageTime = msg.CreatedAt,
                        UnreadCount = 0,
                    };
                }
                else
                {
                    // 只保留最新消息时间和内容（因为已按 CreatedAt 倒序，第一条即最新）
                }

                // 统计未读消息数（只统计发给当前用户且未读的）
                if (!isSender && !msg.IsRead)
                {
                    sessionDict[key].UnreadCount++;
                }
            }

            var model = new MessageIndexViewModel
            {
                Sessions = sessionDict.Values
                    .OrderByDescending(s => s.LastMessageTime)
                    .ToList(),
            };

            return View(model);
        }

        // ================================================================
        // GET: /Message/Chat?userId=2&productId=3
        // 聊天页面
        // ================================================================
        [HttpGet]
        public async Task<IActionResult> Chat(int userId, int? productId = null)
        {
            var currentUserId = GetCurrentUserId();

            // 不能和自己聊天
            if (userId == currentUserId)
            {
                TempData["Error"] = "不能给自己发消息。";
                return RedirectToAction("Index");
            }

            // 查询对方用户
            var otherUser = await _context.Users.FindAsync(userId);
            if (otherUser == null)
            {
                TempData["Error"] = "用户不存在。";
                return RedirectToAction("Index");
            }

            // 只能查看自己参与的聊天（验证通过 SenderId/ReceiverId 查询）
            var allMessages = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m =>
                    (m.SenderId == currentUserId && m.ReceiverId == userId) ||
                    (m.SenderId == userId && m.ReceiverId == currentUserId))
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();

            // 如果 productId 有值，优先显示该商品相关消息；否则显示全部消息
            // 此处简单做法：显示双方所有消息，页面顶部高亮当前关联商品

            // 自动标记未读消息为已读（对方发给当前用户且未读的）
            var unreadMessages = allMessages
                .Where(m => m.SenderId == userId && m.ReceiverId == currentUserId && !m.IsRead)
                .ToList();

            if (unreadMessages.Count > 0)
            {
                foreach (var um in unreadMessages)
                {
                    um.IsRead = true;
                }
                await _context.SaveChangesAsync();
            }

            // 构建商品信息
            Product? product = null;
            if (productId.HasValue)
            {
                product = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == productId.Value);
            }

            // 构建 ChatViewModel
            var chatMessages = allMessages.Select(m => new ChatMessageViewModel
            {
                Id = m.Id,
                SenderId = m.SenderId,
                SenderName = m.Sender.UserName,
                ReceiverId = m.ReceiverId,
                ReceiverName = m.Receiver.UserName,
                Content = m.Content,
                CreatedAt = m.CreatedAt,
                IsMine = m.SenderId == currentUserId,
                IsRead = m.IsRead,
            }).ToList();

            var model = new ChatViewModel
            {
                OtherUserId = userId,
                OtherUserName = otherUser.UserName,
                ProductId = productId,
                ProductTitle = product?.Title,
                ProductImageUrl = product?.ImageUrl,
                ProductPrice = product?.Price,
                Messages = chatMessages,
                SendMessage = new MessageSendViewModel
                {
                    ReceiverId = userId,
                    ProductId = productId,
                },
            };

            return View(model);
        }

        // ================================================================
        // POST: /Message/Send
        // 发送消息
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(MessageSendViewModel model)
        {
            var currentUserId = GetCurrentUserId();

            // 检查当前用户是否被封禁
            if (await IsCurrentUserBlockedAsync())
            {
                TempData["Error"] = "您的账号已被封禁，无法发送消息。";
                return RedirectToAction("Index");
            }

            // 不能给自己发消息
            if (model.ReceiverId == currentUserId)
            {
                TempData["Error"] = "不能给自己发消息。";
                return RedirectToAction("Index");
            }

            // 检查接收人是否存在
            var receiver = await _context.Users.FindAsync(model.ReceiverId);
            if (receiver == null)
            {
                TempData["Error"] = "接收用户不存在。";
                return RedirectToAction("Index");
            }

            // 验证 ModelState
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "消息内容不能为空，且长度不超过 500 个字符。";
                return RedirectToAction("Chat", new { userId = model.ReceiverId, productId = model.ProductId });
            }

            // Content 不能为空或全是空白
            if (string.IsNullOrWhiteSpace(model.Content))
            {
                TempData["Error"] = "消息内容不能为空。";
                return RedirectToAction("Chat", new { userId = model.ReceiverId, productId = model.ProductId });
            }

            // Content 长度限制
            if (model.Content.Length > 500)
            {
                TempData["Error"] = "消息内容不能超过 500 个字符。";
                return RedirectToAction("Chat", new { userId = model.ReceiverId, productId = model.ProductId });
            }

            // 如果 ProductId 有值，检查商品是否存在
            if (model.ProductId.HasValue)
            {
                var productExists = await _context.Products.AnyAsync(p => p.Id == model.ProductId.Value);
                if (!productExists)
                {
                    model.ProductId = null; // 商品不存在则忽略关联
                }
            }

            var message = new Message
            {
                SenderId = currentUserId,
                ReceiverId = model.ReceiverId,
                ProductId = model.ProductId,
                Content = model.Content.Trim(),
                CreatedAt = DateTime.Now,
                IsRead = false,
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {SenderId} 向 {ReceiverId} 发送了消息", currentUserId, model.ReceiverId);

            // 发送成功后跳转回聊天页面
            return RedirectToAction("Chat", new { userId = model.ReceiverId, productId = model.ProductId });
        }
    }
}
